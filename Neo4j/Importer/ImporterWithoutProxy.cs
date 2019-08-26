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
    class ImporterWithoutProxy : IImporter

    {
        private GraphClient graphClient;
        public ImporterWithoutProxy(GraphClient graphClient)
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
                string final = ""; string name = "";

                for (i = 0; i <= xmlnode[0].ChildNodes.Count - 1; i++)
                {
                    final = ""; name = "";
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
                                final = xmlnode[0].ChildNodes.Item(i).ChildNodes.Item(j).InnerText;
                                name = xmlnode[0].ChildNodes.Item(i).ChildNodes.Item(j).InnerText;
                            }
                            else
                            {
                                name = xmlnode[0].ChildNodes.Item(i).ChildNodes.Item(j).InnerText;
                            }
                            parameters += (tempName[1] + ":'" + name + "'");

                        }

                    }

                    var temp = xmlnode[0].ChildNodes.Item(i).Name.Split(':');
                    string tempParam;
                    if (temp[1].Contains('.'))
                    {
                        var temp2 = temp[1].Split('.');
                        elementsGids.Add(final, temp2[1]);
                        parameters += $", type:'{temp2[1]}'";
                        tempParam = $"(Node:{temp2[1]} {{ {parameters}, created:localdatetime('{dateTime}')}})";
                    }
                    else
                    {
                        elementsGids.Add(final, temp[1]);
                        parameters += ", type:'" + temp[1] + "'";
                        tempParam = $"(Node:{temp[1]} {{ {parameters}, created:localdatetime('{dateTime}')}})";

                    }
                    graphClient.Cypher.Create(tempParam).ExecuteWithoutResults();

                }

                for (i = 0; i <= xmlnode[0].ChildNodes.Count - 1; i++)
                {
                    final = ""; name = "";
                    var parameters = "";
                    for (int j = 0; j <= xmlnode[0].ChildNodes.Item(i).ChildNodes.Count - 1; j++)
                    {
                        if (xmlnode[0].ChildNodes.Item(i).ChildNodes.Item(j).Name.Contains("mRID"))
                        {
                            name = xmlnode[0].ChildNodes.Item(i).ChildNodes.Item(j).InnerText;
                            final = name;
                        }
                        if (xmlnode[0].ChildNodes.Item(i).ChildNodes.Item(j).Attributes.Count != 0)
                        {
                            var attrs = Regex.Replace(xmlnode[0].ChildNodes.Item(i).ChildNodes.Item(j).Attributes[0].Value, "#", "");
                            var relationship = xmlnode[0].ChildNodes.Item(i).ChildNodes.Item(j).Name;
                            var tempRel = relationship.Split('.');
                            relationship = tempRel[1];
                            string typeNode;
                            if (elementsGids.TryGetValue(attrs, out typeNode))
                            {
                                try
                                {
                                    var temp = xmlnode[0].ChildNodes.Item(i).Name.Split(':');
                                    graphClient.Cypher.Match($"(a: {temp[1]}), (b: {typeNode})").
                                        Where($"a.mRID='{final}' AND b.mRID='{attrs}'").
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


