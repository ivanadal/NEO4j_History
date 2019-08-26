using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Neo4j
{
	class GidsPreparation
	{
		public void Prepare()
		{
			string values = "";
			using (var reader = new StreamReader(@"C:\Users\admin\Desktop\GIDS.csv"))
			{
				while (!reader.EndOfStream)
				{
					var line = reader.ReadLine();
					values+= line+",";
				}
			}
			Console.WriteLine(values);
			Console.ReadLine();
		}
	}
}
