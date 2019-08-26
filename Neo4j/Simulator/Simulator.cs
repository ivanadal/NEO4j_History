using Neo4jClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Neo4j
{
	public class Simulator
	{
		private List<Breaker> breakers = new List<Breaker>();
		private GraphClient graphClient;
		public Simulator(GraphClient graphClient)
		{
			this.graphClient = graphClient;
		}

		public List<Breaker> GetBreakers()
		{
			var tempBreakers = graphClient.Cypher.Match($"(element:Breaker)")
										.Return(element => element.As<Breaker>()).Results.ToList();
			return tempBreakers;
		}

        public virtual void AddNewNode(string mRID, Type type, string parameters, string creationTime)
        {
            var newNode = $"(Node:{type} {{ {parameters}, created:localdatetime('{creationTime}')}})";
            graphClient.Cypher.Create(newNode).ExecuteWithoutResults();
        }

        public virtual void RemoveNode(string mRID, Type type, string creationTime, string deletionTime)
        {
            string temp = $"MATCH (nodeForDel:{type}) WHERE nodeForDel.mRID='{mRID}' AND nodeForDel.created=localdatetime('{creationTime}')";
            graphClient.Cypher.Match($"(nodeForDel:{type})").
                                        Where($"nodeForDel.mRID='{mRID}' AND nodeForDel.created=localdatetime('{creationTime}')").
                                        Set($"nodeForDel.expired=localdatetime('{deletionTime}')").
                                        ExecuteWithoutResults();
        }

        /// <summary>
        /// (node1)-[:r]->(node2)
        /// </summary>
        /// <param name="node1"></param>
        /// <param name="node2"></param>
        /// <param name="creationTime"></param>
        public virtual void AddNewRelationship(Node node1, Node node2, Relationship rel)
        {
            graphClient.Cypher.Match($"(node1:{node1.type} {{mRID:'{node1.mRID}', created:localdatetime('{node1.created}')}})"
                                        + $", (node2:{node2.type} {{mRID:'{node2.mRID}', created:localdatetime('{node2.created}')}})").
                                        Create($"(node1)-[:{rel.name}{{name:'{rel.name}', created:localdatetime('{ConvertDateTimeToString(rel.created)}')}}]->(node2)").
                                        ExecuteWithoutResults();
        }

        public virtual void RemoveRelationship(Node node1, Node node2, string deletionTime, Relationship rel)
        {
            var temp = $"(node1:{node1.type} {{mRID:'{node1.mRID}', created:localdatetime('{node1.created}')}})"
                + $"-[r:{rel.name} {{rel.created:'{ConvertDateTimeToString(rel.created)}'}}]-(node2:{node2.type}"
            + $"{{mRID:'{node2.mRID}', created:localdatetime('{node2.created}')}})";
            graphClient.Cypher.Match($"(node1:{node1.type} {{mRID:'{node1.mRID}', created:localdatetime('{node1.created}')}})"
                                           + $"-[r:{rel.name} {{created:localdatetime('{ConvertDateTimeToString(rel.created)}')}}]-(node2:{node2.type}"
                                           + $"{{mRID:'{node2.mRID}', created:localdatetime('{node2.created}')}})").
                                           Set($"r.expired=localdatetime('{deletionTime}')").
                                           ExecuteWithoutResults();

        }
        public string ConvertDateTimeToString(DateTime dateTime)
        {
            return $"{dateTime.Year}-{dateTime.Month}-{dateTime.Day}T{dateTime.Hour}:{dateTime.Minute}:{dateTime.Second}";
        }

    }
}
