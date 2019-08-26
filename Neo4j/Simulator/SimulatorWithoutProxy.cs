using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Neo4jClient;

namespace Neo4j
{
    public class SimulatorWithoutProxy : Simulator, ISimulate
    {
        private GraphClient graphClient;
        public SimulatorWithoutProxy(GraphClient graphClient) 
        {
            this.graphClient = graphClient;
        }

        public void UpdateExistingNode(string mRID, string type, string creationTime, int status)
        {
            List<NodeRel> inEdges = GetIncomingEdges(mRID, type);
            List<NodeRel> outEdges = GetOutcomingEdges(mRID, type);
            CreateNodeAndRelWithPreviousNode(mRID, type, creationTime, status);

            foreach (var inRel in inEdges)
            {
                graphClient.Cypher.Match($"(newNode:{type}), (oldNode: {inRel.Node.type})").
                                        Where($"newNode.mRID='{mRID}' AND newNode.created=localdatetime('{creationTime}') AND oldNode.mRID='{inRel.Node.mRID}'").
                                        Create($"(newNode)<-[:{inRel.Relationship.name} {{name:'{inRel.Relationship.name}', created:localdatetime('{creationTime}')}}]-(oldNode)")
                                        .ExecuteWithoutResults();
            }
            //TO-DO: ne radi
            foreach (var outRel in outEdges)
            {
                graphClient.Cypher.Match($"(newNode:{type}), (oldNode:{outRel.Node.type})").
                                        Where($"newNode.mRID='{mRID}' AND newNode.created=localdatetime('{creationTime}') AND oldNode.mRID='{outRel.Node.mRID}'").
                                        Create($"(newNode)-[:{outRel.Relationship.name} {{name:'{outRel.Relationship.name}', created:localdatetime('{creationTime}')}}]->(oldNode)")
                                        .ExecuteWithoutResults();
            }

        }

        //match(newNode:Breaker), (oldNode: Breaker) where NOT(oldNode{ mRID: '48f7be3a-e9ba-4adc-9aa2-58e8fe7d25ff_PB'})-[:NEXT]->()
        //AND newNode.mRID='48f7be3a-e9ba-4adc-9aa2-58e8fe7d25ff_PB' AND oldNode.created<> localdatetime('2019-02-04T11:00:24') AND 
        //oldNode.mRID='48f7be3a-e9ba-4adc-9aa2-58e8fe7d25ff_PB' with newNode, oldNode Create((oldNode)-[:NEXT]->(newNode));

        public void CreateNodeAndRelWithPreviousNode(string mRID, string type, string creationTime, int status)
        {
            //TO-DO
            var parameters = "";
            DateTime dt = DateTime.Parse(creationTime);
            var goodDateTimeFormat = this.ConvertDateTimeToString(dt);
            var newNode = $"(Node:{type} {{mRID:'{mRID}', name:'{type}', status:'{status}', created:localdatetime('{goodDateTimeFormat}')}})";
            graphClient.Cypher.Create(newNode).ExecuteWithoutResults();
            graphClient.Cypher.Match($"(newNode:{type}), (oldNode: {type})").
                                        Where($"NOT (oldNode{{ mRID: '{mRID}'}})-[:NEXT]->() AND newNode.mRID='{mRID}' AND newNode.created=localdatetime('{goodDateTimeFormat}') AND oldNode.created<>localdatetime('{goodDateTimeFormat}') AND oldNode.mRID='{mRID}'").
                                        With("newNode, oldNode").
                                        Create($"(oldNode)-[:NEXT{{name:'NEXT'}}]->(newNode)").ExecuteWithoutResults();


        }

        public void CreateNodeAndRelWithAllIncomingAndOutcoming(string mRID, string type, string creationTime, int status)
        {
            //TO-DO
            var parameters = "";
            DateTime dt = DateTime.Parse(creationTime);
            var creationTimeGoodFormat = this.ConvertDateTimeToString(dt);
            var newNode = $"(Node:{type} {{mRID:'{mRID}', name:'{type}', status:'{status}', created:localdatetime('{creationTimeGoodFormat}')}})";
            graphClient.Cypher.Create(newNode).ExecuteWithoutResults();

            List<NodeRel> inEdges = GetIncomingEdges(mRID, type);
            List<NodeRel> outEdges = GetOutcomingEdges(mRID, type);

            foreach (var inRel in inEdges)
            {
                if (inRel.Node.type == null)
                    inRel.Node.type = GetTypeOfNode(inRel.Node.mRID);
                if (inRel.Node.type != null)
                    graphClient.Cypher.Match($"(newNode:{type}), (oldNode: {inRel.Node.type})").
                                        Where($"newNode.mRID='{mRID}' AND newNode.created=localdatetime('{creationTimeGoodFormat}') AND oldNode.mRID='{inRel.Node.mRID}'").
                                        Create($"(newNode)<-[:{inRel.Relationship.name} {{name:'{inRel.Relationship.name}', created:localdatetime('{creationTimeGoodFormat}')}}]-(oldNode)")
                                        .ExecuteWithoutResults();
            }

            foreach (var outRel in outEdges)
            {
                if (outRel.Node.type == null)
                    outRel.Node.type = GetTypeOfNode(outRel.Node.mRID);
                if (outRel.Node.type != null)
                    graphClient.Cypher.Match($"(newNode:{type}), (oldNode:{outRel.Node.type})").
                                            Where($"newNode.mRID='{mRID}' AND newNode.created=localdatetime('{creationTimeGoodFormat}') AND oldNode.mRID='{outRel.Node.mRID}'").
                                            Create($"(newNode)-[:{outRel.Relationship.name} {{name:'{outRel.Relationship.name}', created:localdatetime('{creationTimeGoodFormat}')}}]->(oldNode)")
                                            .ExecuteWithoutResults();
            }


        }

        public string GetTypeOfNode(string mRID)
        {
            var res = graphClient.Cypher.Match("(n)").Where($"n.mRID='{mRID}'").Return((n) => n.As<Node>()).Results.ToList();
            if (res.Count != 0)
            {
                return res.FirstOrDefault().type;
            }
            return null;
        }

        public void GetNodeProperties(string mRID, string type)
        {
            var test = graphClient.Cypher.Match($"(element: {type} {{ mRID: '{mRID}'}})")
                                        .Return(element => element.As<string>()).Results.ToList();
        }

        //PRONADJI POSLEDNJI koji nema next vezu: match (b: Breaker { mRID: '48f7be3a-e9ba-4adc-9aa2-58e8fe7d25ff_PB'}) where NOT(b)-[:NEXT]->()  return b
        public List<NodeRel> GetIncomingEdges(string mRID, string type)
        {
            var str = $"(element: {type} {{ mRID: '{mRID}'}})<-[r]-(inNode)";
            List<NodeRel> rels = new List<NodeRel>();
            try
            {
                rels = graphClient.Cypher.Match($"(element: {type} {{ mRID: '{mRID}'}})<-[r]-(inNode)")
                                            .Where($"NOT (element{{ mRID: '{mRID}'}})-[:NEXT]->() AND element.mRID='{mRID}' AND NOT r.name='NEXT' AND inNode.expired is null")
                                            .Return((r, inNode) => new NodeRel
                                            {
                                                Relationship = r.As<Relationship>(),
                                                Node = inNode.As<Node>(),
                                            }).Results.ToList();
            }
            catch (Exception e)
            {

            }
            return rels;
        }

        public List<NodeRel> GetOutcomingEdges(string mRID, string type)
        {
            var str = $"(element: {type} {{ mRID: '{mRID}'}})<-[r]-(outNode)";
            List<NodeRel> rels = new List<NodeRel>();
            try
            {
                rels = graphClient.Cypher.Match($"(element: {type} {{ mRID: '{mRID}'}})-[r]->(outNode)")
                                            .Where($"NOT (element{{ mRID: '{mRID}'}})-[:NEXT]->() AND element.mRID='{mRID}' AND outNode.expired is null")
                                            .Return((r, outNode) => new NodeRel
                                            {
                                                Relationship = r.As<Relationship>(),
                                                Node = outNode.As<Node>(),
                                            }).Results.ToList();
            }
            catch (Exception e)
            {

            }
            return rels;
        }

        public void AddNewNode(string mRID, Type type, string parameters, string creationTime)
        {
            throw new NotImplementedException();
        }

        public void RemoveNode(string mRID, Type type, string creationTime, string deletionTime)
        {
            throw new NotImplementedException();
        }

        public void AddNewRelationship(Node node1, Node node2, Relationship rel)
        {
            throw new NotImplementedException();
        }

        public void RemoveRelationship(Node node1, Node node2, string deletionTime, Relationship rel)
        {
            throw new NotImplementedException();
        }
    }
}

