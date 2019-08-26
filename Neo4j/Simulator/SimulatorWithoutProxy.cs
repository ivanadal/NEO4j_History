using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Neo4j.Simulator
{
    class SimulatorWithoutProxy : Simulator, ISimulate
    {
        public void AddNewNode(string mRID, Type type, string parameters, string creationTime)
        {
            throw new NotImplementedException();
        }

        public void AddNewRelationship(Node node1, Node node2, Relationship rel)
        {
            throw new NotImplementedException();
        }

        public void CreateNodeAndRelWithPreviousNode(string mRID, string type, string creationTime, int status)
        {
            throw new NotImplementedException();
        }

        public void RemoveNode(string mRID, Type type, string creationTime, string deletionTime)
        {
            throw new NotImplementedException();
        }

        public void RemoveRelationship(Node node1, Node node2, string deletionTime, Relationship rel)
        {
            throw new NotImplementedException();
        }

        public void UpdateExistingNode(string mRID, string type, string creationTime, int status)
        {
            throw new NotImplementedException();
        }
    }
}
