using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Neo4jClient;

namespace Neo4j
{
    public class SimulatorWithProxy : Simulator, ISimulate
    {
        private GraphClient graphClient;
        public SimulatorWithProxy(GraphClient graphClient) : base(graphClient)
        {
            this.graphClient = graphClient;
        }

        public void CreateNodeAndRelWithPreviousNode(string mRID, string type, string creationTime, int status)
        {
            throw new NotImplementedException();
        }

        public void UpdateExistingNode(string mRID, string type, string creationTime, int status)
        {
            //TO-DO
            Node nodeIN = GetNodeIn(mRID, type);
            Node nodeOUT = GetNodeOut(mRID, type);
            var parameters = "";
            var newNode = $"(Node:{type} {{ {parameters}, created:localdatetime({creationTime})}})";
            graphClient.Cypher.Create(newNode).ExecuteWithoutResults();
            graphClient.Cypher.Match($"(newNode:{type}, (oldNode)").
                                        Where("newNode.mRID='" + mRID + " AND oldNode.mRID='" + nodeIN.mRID).
                                        Create($"(newNode)<-[:CONTAINS {{name:'CONTAINS', created:localdatetime('{creationTime}')}}]-(oldNode)")
                                        .ExecuteWithoutResults();
            graphClient.Cypher.Match($"(newNode:{type}, (oldNode)").
                                        Where("newNode.mRID='" + mRID + " AND oldNode.mRID='" + nodeOUT.mRID).
                                        Create($"(newNode)<-[:CONTAINS {{name:'CONTAINS', created:localdatetime('{creationTime}')}}]-(oldNode)")
                                        .ExecuteWithoutResults();
        }

        public Node GetNodeIn(string mRID, string type)
        {
            //TO-DO: zavisno od tipa ce morati razliciti objekti da se kreiraju
            var node = graphClient.Cypher.Match($"(element: {type}_IN {{ mRID: '{mRID}'}})")
                                        .Return(element => element.As<Node>()).Results.ToList();
            return node.FirstOrDefault();
        }

        public Node GetNodeOut(string mRID, string type)
        {
            //TO-DO: zavisno od tipa ce morati razliciti objekti da se kreiraju
            var node = graphClient.Cypher.Match($"(element: {type}_OUT {{ mRID: '{mRID}'}})")
                                        .Return(element => element.As<Node>()).Results.ToList();
            return node.FirstOrDefault();
        }
        public override void AddNewNode(string mRID, Type type, string parameters, string creationTime)
        {
            base.AddNewNode(mRID, type, parameters, creationTime);
            var parametersIN = parameters.Replace("mRID", "mRID_IN");
            parametersIN += $", type:'{type}_IN'";
            var parametersOUT = parameters.Replace("mRID", "mRID_OUT");
            parametersOUT += $", type:'{type}_OUT'";

            AddIN_OUTNode(type, parametersIN, creationTime, "_IN");
            AddIN_OUTNode(type, parametersOUT, creationTime, "_OUT");
        }

        public void AddIN_OUTNode(Type type, string parameters, string creationTime, string inOut)
        {
            var node = $"(Node: {type}{inOut} {{ {parameters}, created:localdatetime('{creationTime}')}})";
            graphClient.Cypher.Create(node).ExecuteWithoutResults();
        }

        public override void RemoveNode(string mRID, Type type, string creationTime, string deletionTime)
        {
            base.RemoveNode(mRID, type, creationTime, deletionTime);
            RemoveIN_OUTNode(mRID, type, creationTime, deletionTime, "_IN");
            RemoveIN_OUTNode(mRID, type, creationTime, deletionTime, "_OUT");
        }

        public void RemoveIN_OUTNode(string mRID, Type type, string creationTime, string deletionTime, string inOut)
        {
            graphClient.Cypher.Match($"(nodeForDel:{type}{inOut})").
                                        Where($"nodeForDel.mRID{inOut}='{mRID}' AND nodeForDel.created=localdatetime('{creationTime}')").
                                        Set($"nodeForDel.expired=localdatetime('{deletionTime}')").
                                        ExecuteWithoutResults();
        }

        public override void AddNewRelationship(Node node1, Node node2, Relationship rel)
        {
            base.AddNewRelationship(node1, node2, rel);

            //TO-DO: Dodati IN i OUT veze
            graphClient.Cypher.Match($"(node1:{node1.type} {{mRID:'{node1.mRID}', created:localdatetime('{node1.created}')}})"
                                        + $", (node2:{node2.type} {{mRID:'{node2.mRID}', created:localdatetime('{node2.created}')}})").
                                        Create($"(node1)-[:{rel.name}{{name:'{rel.name}', created:localdatetime('{ConvertDateTimeToString(rel.created)}')}}]->(node2)").
                                        ExecuteWithoutResults();
        }

        public void RemoveRelationship(Node node1, Node node2, string deletionTime, Relationship rel)
        {
            base.RemoveRelationship(node1, node2, deletionTime, rel);

            //TO-DO: Obrisati IN i OUT veze
            var temp = $"(node1:{node1.type} {{mRID:'{node1.mRID}', created:localdatetime('{node1.created}')}})"
                + $"-[r:{rel.name} {{rel.created:'{ConvertDateTimeToString(rel.created)}'}}]-(node2:{node2.type}"
            + $"{{mRID:'{node2.mRID}', created:localdatetime('{node2.created}')}})";
            graphClient.Cypher.Match($"(node1:{node1.type} {{mRID:'{node1.mRID}', created:localdatetime('{node1.created}')}})"
                                           + $"-[r:{rel.name} {{created:localdatetime('{ConvertDateTimeToString(rel.created)}')}}]-(node2:{node2.type}"
                                           + $"{{mRID:'{node2.mRID}', created:localdatetime('{node2.created}')}})").
                                           Set($"r.expired=localdatetime('{deletionTime}')").
                                           ExecuteWithoutResults();

        }
    }
}
