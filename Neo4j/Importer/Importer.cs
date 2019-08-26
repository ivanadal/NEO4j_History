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
				

			
		}
	}
}
