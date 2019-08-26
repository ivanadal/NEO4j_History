using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Neo4j
{
	public interface ISimulate
	{
		void UpdateExistingNode(string mRID, string type, string creationTime, int status);
		void AddNewNode(string mRID, Type type, string parameters, string creationTime);
		void RemoveNode(string mRID, Type type, string creationTime, string deletionTime);
		void AddNewRelationship(Node node1, Node node2, Relationship rel);
		void RemoveRelationship(Node node1, Node node2, string deletionTime, Relationship rel);
		void CreateNodeAndRelWithPreviousNode(string mRID, string type, string creationTime, int status);
	}
}
