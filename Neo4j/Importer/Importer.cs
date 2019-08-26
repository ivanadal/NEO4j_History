using Neo4jClient;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml;

namespace Neo4j
{
    public class Importer : IImporter
    {
        private GraphClient graphClient;
        public Importer(GraphClient graphClient)
        {
            this.graphClient = graphClient;
        }

        public void Import()
        {
            int i = 0;
            foreach (string file in Directory.EnumerateFiles("C:\\Users\\admin\\Desktop\\Exports", "*.xml"))
            {
                XmlDataDocument xmldoc = new XmlDataDocument();
                xmldoc.Load(file);
                string dateTime = "2019301T11:00:24";
                Dictionary<string, string> elementsGids = new Dictionary<string, string>();
                XmlNamespaceManager nsmgr = new XmlNamespaceManager(xmldoc.NameTable);
                nsmgr.AddNamespace("rdf", "http://www.w3.org/1999/02/22-rdf-syntax-ns#");
                XmlNodeList xmlnode = xmldoc.SelectNodes("//rdf:RDF", nsmgr);
                string name = ""; string finalmRID = "";

                //kreiranje node-ova

                for (i = 0; i <= xmlnode[0].ChildNodes.Count - 1; i++)
                {
                    finalmRID = ""; name = "";
                    var parameters = "";
                    if (xmlnode[0].ChildNodes.Item(i).Name.Contains("PSRType") || xmlnode[0].ChildNodes.Item(i).Name.Contains("Diagram"))
                    {
                        continue;
                    }
                    for (int j = 0; j <= xmlnode[0].ChildNodes.Item(i).ChildNodes.Count - 1; j++)
                    {
                        if (xmlnode[0].ChildNodes.Item(i).ChildNodes.Item(j).InnerText != "")
                        {
                            if (j != 0 && j <= xmlnode[0].ChildNodes.Item(i).ChildNodes.Count && parameters != "")
                            {
                                parameters += ",";
                            }
                            var tempName = xmlnode[0].ChildNodes.Item(i).ChildNodes.Item(j).Name.Split('.');


                            if (xmlnode[0].ChildNodes.Item(i).ChildNodes.Item(j).Name.Contains("mRID"))
                            {
                                finalmRID = xmlnode[0].ChildNodes.Item(i).ChildNodes.Item(j).InnerText;
                                name = xmlnode[0].ChildNodes.Item(i).ChildNodes.Item(j).InnerText;
                            }
                            else
                            {
                                name = xmlnode[0].ChildNodes.Item(i).ChildNodes.Item(j).InnerText;
                            }
                            parameters += (tempName[1] + ":'" + name + "'");

                        }

                    }

                    var parametersIN = parameters;
                    var parametersOUT = parameters;
                    parametersIN = parametersIN.Replace("mRID", "mRID_IN");
                    parametersOUT = parametersOUT.Replace("mRID", "mRID_OUT");

                    var temp = xmlnode[0].ChildNodes.Item(i).Name.Split(':');
                    string node, node_IN, node_OUT;
                    if (temp[1].Contains('.'))
                    {
                        var temp2 = temp[1].Split('.');
                        elementsGids.Add(finalmRID, temp2[1]);
                        parameters += $", type:'{temp2[1]}'";
                        parametersIN += $", type:'{temp2[1]}_IN'";
                        parametersOUT += $", type:'{temp2[1]}_IN'";
                        node = $"(Node:{temp2[1]} {{ {parameters}, created:localdatetime('{dateTime}')}})";
                        node_IN = $"(Node: {temp2[1]}_IN {{ {parametersIN}, created:localdatetime('{dateTime}')}})";
                        node_OUT = $"(Node: {temp2[1]}_OUT {{ {parametersOUT}, created:localdatetime('{dateTime}')}})";
                    }
                    else
                    {
                        elementsGids.Add(finalmRID, temp[1]);
                        parameters += $", type:'{temp[1]}'";
                        parametersIN += $", type:'{temp[1]}_IN'";
                        parametersOUT += $", type:'{temp[1]}_IN'";
                        node = $"(Node:{temp[1]} {{ {parameters}, created:localdatetime('{dateTime}')}})";
                        node_IN = $"(Node: {temp[1]}_IN {{ {parametersIN}, created:localdatetime('{dateTime}')}})";
                        node_OUT = $"(Node: {temp[1]}_OUT {{ {parametersOUT}, created:localdatetime('{dateTime}')}})";
                    }
                    graphClient.Cypher.Create(node).ExecuteWithoutResults();

                    //kreiranje PROXY node-ova
                    graphClient.Cypher.Create(node_IN).ExecuteWithoutResults();
                    graphClient.Cypher.Create(node_OUT).ExecuteWithoutResults();
                    graphClient.Cypher.Match($"(a:{temp[1]}), (b:{temp[1]}_IN)").
                                        Where($"a.mRID='{finalmRID}' AND b.mRID_IN='{finalmRID}'").
                                        Create($"(a)<-[:CONTAINS {{created:localdatetime('{dateTime}')}}]-(b)").ExecuteWithoutResults();
                    graphClient.Cypher.Match($"(a:{temp[1]}), (b:{ temp[1]}_OUT)").
                                        Where($"a.mRID='{finalmRID}' AND b.mRID_OUT='{finalmRID}'").
                                        Create($"(a)-[:CONTAINS {{created:localdatetime('{dateTime}')}}]->(b)").ExecuteWithoutResults();
                }

                // kreiranje veza
                for (i = 0; i <= xmlnode[0].ChildNodes.Count - 1; i++)
                {
                    finalmRID = ""; name = "";
                    for (int j = 0; j <= xmlnode[0].ChildNodes.Item(i).ChildNodes.Count - 1; j++)
                    {
                        if (xmlnode[0].ChildNodes.Item(i).ChildNodes.Item(j).Name.Contains("mRID"))
                        {
                            name = xmlnode[0].ChildNodes.Item(i).ChildNodes.Item(j).InnerText;
                            finalmRID = name;
                        }
                        if (xmlnode[0].ChildNodes.Item(i).ChildNodes.Item(j).Attributes.Count != 0)
                        {
                            var gid = Regex.Replace(xmlnode[0].ChildNodes.Item(i).ChildNodes.Item(j).Attributes[0].Value, "#", "");
                            var relationship = xmlnode[0].ChildNodes.Item(i).ChildNodes.Item(j).Name;
                            var tempRel = relationship.Split('.');
                            relationship = tempRel[1];
                            string typeNode;
                            if (elementsGids.TryGetValue(gid, out typeNode))
                            {
                                try
                                {
                                    var temp = xmlnode[0].ChildNodes.Item(i).Name.Split(':');
                                    graphClient.Cypher.Match($"(a:{temp[1]}_OUT), (b:{typeNode}_IN)").
                                        Where($"a.mRID_OUT='{finalmRID}' AND b.mRID_IN='{gid}'").
                                        Create($"(a)-[:{relationship} {{created:localdatetime('{dateTime}'), name:'{relationship}'}}]->(b)").ExecuteWithoutResults();
                                }
                                catch (Exception e)
                                {
                                    Console.WriteLine(e.Message);
                                }
                            }
                            else
                                Console.WriteLine("Error no gid in a list");
                        }
                    }
                }

            }
        }
    }
}
