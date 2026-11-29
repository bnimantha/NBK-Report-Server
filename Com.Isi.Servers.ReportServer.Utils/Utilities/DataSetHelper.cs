using System;
using System.Collections;
using System.Data;

namespace Com.Isi.Servers.ReportServer.Utils
{
	/// <summary>
	/// Summary description for DataSetHelper.
	/// </summary>
	public class DataSetHelper
	{
		private class FieldInfo
		{
			public string RelationName;
			public string FieldName;	//source table field name
			public string FieldAlias;	//destination table field name
			public string Aggregate;
		}

		private System.Collections.ArrayList m_FieldInfo; 
		private string m_FieldList;
		private System.Collections.ArrayList GroupByFieldInfo; 
		private string GroupByFieldList;

		public DataSet ds;
		public DataSetHelper(ref DataSet DataSet)
		{
			ds = DataSet;
		}
		public DataSetHelper()
		{
			ds = null;
		}
		private bool ColumnEqual(object A, object B)
		{

			// Compares two values to see if they are equal. Also compares DBNULL.Value.
			// Note: If your DataTable contains object fields, then you must extend this
			// function to handle them in a meaningful way if you intend to group on them.

			if ( A == DBNull.Value && B == DBNull.Value ) //  both are DBNull.Value
				return true;
			if ( A == DBNull.Value || B == DBNull.Value ) //  only one is DBNull.Value
				return false;
			return ( A.Equals(B) );  // value type standard comparison
		}


		private void ParseFieldList(string FieldList, bool AllowRelation)
		{
			/*
			 * This code parses FieldList into FieldInfo objects  and then
			 * adds them to the m_FieldInfo private member
			 *
			 * FieldList systax:  [relationname.]fieldname[ alias], ...
			*/
			if (m_FieldList == FieldList) return;
			m_FieldInfo = new System.Collections.ArrayList();
			m_FieldList = FieldList;
			FieldInfo Field; string[] FieldParts; string[] Fields=FieldList.Split(',');
			int i;
			for (i=0; i<=Fields.Length-1; i++)
			{
				Field=new FieldInfo();
				//parse FieldAlias
				FieldParts = Fields[i].Trim().Split(' ');
				switch (FieldParts.Length)
				{
					case 1:
						//to be set at the end of the loop
						break;
					case 2:
						Field.FieldAlias=FieldParts[1];
						break;
					default:
						throw new Exception("Too many spaces in field definition: '" + Fields[i] + "'.");
				}
				//parse FieldName and RelationName
				FieldParts = FieldParts[0].Split('.');
				switch (FieldParts.Length)
				{
					case 1:
						Field.FieldName=FieldParts[0];
						break;
					case 2:
						if (AllowRelation==false)
							throw new Exception("Relation specifiers not permitted in field list: '" + Fields[i] + "'.");
						Field.RelationName = FieldParts[0].Trim();
						Field.FieldName=FieldParts[1].Trim();
						break;
					default:
						throw new Exception("Invalid field definition: " + Fields[i] + "'.");
				}
				if (Field.FieldAlias==null)
					Field.FieldAlias = Field.FieldName;
				m_FieldInfo.Add (Field);
			}
		}

		public DataTable SelectDistinct(string TableName, DataTable SourceTable, string FieldName)
		{
			DataTable dt = new DataTable(TableName);
			dt.Columns.Add(FieldName, SourceTable.Columns[FieldName].DataType);

			object LastValue = null;
			foreach (DataRow dr in SourceTable.Select("", FieldName))
			{
				if (  LastValue == null || !(ColumnEqual(LastValue, dr[FieldName])) )
				{
					LastValue = dr[FieldName];
					dt.Rows.Add(new object[]{LastValue});
				}
			}
			if (ds != null)
				ds.Tables.Add(dt);
			return dt;
		}
		private void ParseGroupByFieldList(string FieldList)
		{
			/*
			* Parses FieldList into FieldInfo objects and adds them to the GroupByFieldInfo private member
			*
			* FieldList syntax: fieldname[ alias]|operatorname(fieldname)[ alias],...
			*
			* Supported Operators: count,sum,max,min,first,last
			*/
			if (GroupByFieldList == FieldList) return;
			GroupByFieldInfo = new System.Collections.ArrayList();
			FieldInfo Field; string[] FieldParts; string[] Fields = FieldList.Split(',');
			for (int i=0; i<=Fields.Length-1;i++)
			{
				Field = new FieldInfo();
				//Parse FieldAlias
				FieldParts = Fields[i].Trim().Split(' ');
				switch (FieldParts.Length)
				{
					case 1:
						//to be set at the end of the loop
						break;
					case 2:
						Field.FieldAlias = FieldParts[1];
						break;
					default:
						throw new ArgumentException("Too many spaces in field definition: '" + Fields[i] + "'.");
				}
				//Parse FieldName and Aggregate
				FieldParts = FieldParts[0].Split('(');
				switch (FieldParts.Length)
				{
					case 1:
						Field.FieldName = FieldParts[0];
						break;
					case 2:
						Field.Aggregate = FieldParts[0].Trim().ToLower();    //we're doing a case-sensitive comparison later
						Field.FieldName = FieldParts[1].Trim(' ', ')');
						break;
					default:
						throw new ArgumentException("Invalid field definition: '" + Fields[i] + "'.");
				}
				if (Field.FieldAlias==null)
				{
					if (Field.Aggregate==null)
						Field.FieldAlias=Field.FieldName;
					else
						Field.FieldAlias = Field.Aggregate + "of" + Field.FieldName;
				}
				GroupByFieldInfo.Add(Field);
			}
			GroupByFieldList = FieldList;
		}

		private DataTable CreateGroupByTable(string TableName, DataTable SourceTable, string FieldList)
		{
			/*
			 * Creates a table based on aggregates of fields of another table
			 *
			 * RowFilter affects rows before GroupBy operation. No "Having" support
			 * though this can be emulated by subsequent filtering of the table that results
			 *
			 *  FieldList syntax: fieldname[ alias]|aggregatefunction(fieldname)[ alias], ...
			*/
			if (FieldList == null)
			{
				throw new ArgumentException("You must specify at least one field in the field list.");
				//return CreateTable(TableName, SourceTable);
			}
			else
			{
				DataTable dt = new DataTable(TableName);
				ParseGroupByFieldList(FieldList);
				foreach (FieldInfo Field in GroupByFieldInfo)
				{
					DataColumn dc  = SourceTable.Columns[Field.FieldName];
					if (Field.Aggregate==null)
						dt.Columns.Add(Field.FieldAlias, dc.DataType, dc.Expression);
					else
						dt.Columns.Add(Field.FieldAlias, dc.DataType);
				}
				if (ds != null)
					ds.Tables.Add(dt);
				return dt;
			}
		}

		private void InsertGroupByInto(DataTable DestTable, DataTable SourceTable, string FieldList, string RowFilter, string GroupBy)
		{
			/*
			 * Copies the selected rows and columns from SourceTable and inserts them into DestTable
			 * FieldList has same format as CreateGroupByTable
			*/
			if (FieldList == null)
				throw new ArgumentException("You must specify at least one field in the field list.");
			ParseGroupByFieldList(FieldList);	//parse field list
			ParseFieldList(GroupBy,false);			//parse field names to Group By into an arraylist
			DataRow[] Rows = SourceTable.Select(RowFilter, GroupBy);
			DataRow LastSourceRow = null, DestRow = null; bool SameRow; int RowCount=0;
			foreach(DataRow SourceRow in Rows)
			{
				SameRow=false;
				if (LastSourceRow!=null)
				{
					SameRow=true;
					foreach(FieldInfo Field in m_FieldInfo)
					{
						if (!ColumnEqual(LastSourceRow[Field.FieldName], SourceRow[Field.FieldName]))
						{
							SameRow=false;
							break;
						}
					}
					if (!SameRow)
						DestTable.Rows.Add(DestRow);
				}
				if (!SameRow)
				{
					DestRow = DestTable.NewRow();
					RowCount=0;
				}
				RowCount+=1;
				foreach(FieldInfo Field in GroupByFieldInfo)
				{
					switch(Field.Aggregate)    //this test is case-sensitive
					{
						case null:        //implicit last
						case "":        //implicit last
						case "last":
							DestRow[Field.FieldAlias]=SourceRow[Field.FieldName];
							break;
						case "first":
							if (RowCount==1)
								DestRow[Field.FieldAlias]=SourceRow[Field.FieldName];
							break;
						case "count":
							DestRow[Field.FieldAlias]=RowCount;
							break;
						case "sum":
							DestRow[Field.FieldAlias]=Add(DestRow[Field.FieldAlias], SourceRow[Field.FieldName]);
							break;
						case "max":
							DestRow[Field.FieldAlias]=Max(DestRow[Field.FieldAlias], SourceRow[Field.FieldName]);
							break;
						case "min":
							if (RowCount==1)
								DestRow[Field.FieldAlias]=SourceRow[Field.FieldName];
							else
								DestRow[Field.FieldAlias]=Min(DestRow[Field.FieldAlias], SourceRow[Field.FieldName]);
							break;
					}
				}
				LastSourceRow = SourceRow;
			}
			if(DestRow!=null)
				DestTable.Rows.Add(DestRow);
		}


		private FieldInfo LocateFieldInfoByName(System.Collections.ArrayList FieldList, string Name)
		{
			//Looks up a FieldInfo record based on FieldName
			foreach (FieldInfo Field in FieldList)
			{
				if (Field.FieldName==Name)
					return Field;
			}
			return null;
		}



		private object Min(object a, object b)
		{
			//Returns MIN of two values - DBNull is less than all others
			if ((a is DBNull) || (b is DBNull))
				return DBNull.Value;
			if (((IComparable)a).CompareTo(b)==-1)
				return a;
			else
				return b;
		}

		private object Max(object a, object b)
		{
			//Returns Max of two values - DBNull is less than all others
			if (a is DBNull)
				return b;
			if (b is DBNull)
				return a;
			if (((IComparable)a).CompareTo(b)==1)
				return a;
			else
				return b;
		}

		private object Add(object a, object b)
		{
			//Adds two values - if one is DBNull, then returns the other
			if (a is DBNull)
				return b;
			if (b is DBNull)
				return a;
            
			//return ((decimal)a + (decimal)b);
            return (decimal.Parse(a.ToString()) + decimal.Parse(b.ToString()));
		}

		public DataTable SelectGroupBy(string TableName, DataTable SourceTable, string FieldList,string RowFilter, string GroupBy)
		{
			/*
			 * Selects data from one DataTable to another and performs various aggregate functions
			 * along the way. See InsertGroupByInto and ParseGroupByFieldList for supported aggregate functions.
			 */
			DataTable dt = CreateGroupByTable(TableName, SourceTable, FieldList);
			InsertGroupByInto(dt, SourceTable, FieldList, RowFilter, GroupBy);
			return dt;
		}

        public DataTable DataTableSelect(DataTable SourceTable, string filterExpression)
        {
            if (SourceTable == null)
                return null;
            DataTable results = SourceTable.Clone();
            DataRow[] rows = SourceTable.Select(filterExpression);
            foreach (DataRow row in rows)
            {
                results.ImportRow(row);
            }

            return results;
        }

        public DataTable CreateJoinTable(String TableName, DataTable SourceTable, String FieldList)
        {

            // Creates a table based on fields of another table and related parent tables
            //
            // FieldList syntax: [relationname.]fieldname[ alias][,[relationname.]fieldname[ alias]]...
            //
            if (FieldList == "")
            {
                throw new ArgumentException("You must specify at least one field in the field list.");
                // Return CreateTable(TableName, SourceTable)
            }
            else
            {
                DataTable dt = new DataTable(TableName);
                ParseFieldList(FieldList, false);
                DataColumn dc;
                foreach (FieldInfo Field in m_FieldInfo)
                {
                    if (Field.RelationName == "")
                    {
                        dc = SourceTable.Columns[Field.FieldName];
                        dt.Columns.Add(Field.FieldAlias, dc.DataType);
                    }
                    else
                    {
                        dc = SourceTable.ParentRelations[Field.RelationName].ParentTable.Columns[Field.FieldName];
                        dt.Columns.Add(Field.FieldAlias, dc.DataType);
                    }
                }
                if (ds != null) ds.Tables.Add(dt);
                return dt;
            }
        }

        public void InsertJoinInto(DataTable DestTable, DataTable SourceTable, String FieldList, String RowFilter, String Sort)
        {
            //
            // Copies the selected rows and columns from SourceTable and then inserts them to DestTable
            // FieldList has same format as CreateJoinTable
            //
            if (FieldList == "")
            {
                throw new ArgumentException("You must specify at least one field in the field list.");
                // InsertInto(DestTable, SourceTable, RowFilter, Sort);
            }
            else
            {
                ParseFieldList(FieldList, false);
                DataRow[] Rows = SourceTable.Select(RowFilter, Sort);
                DataRow ParentRow, DestRow;

                foreach (DataRow SourceRow in Rows)
                {
                    DestRow = DestTable.NewRow();
                    foreach (FieldInfo Field in m_FieldInfo)
                    {
                        if (Field.RelationName == "")
                        {
                            DestRow[Field.FieldAlias] = SourceRow[Field.FieldName];
                        }
                        else
                        {
                            ParentRow = SourceRow.GetParentRow(Field.RelationName);
                            DestRow[Field.FieldAlias] = ParentRow[Field.FieldName];

                        }
                    }
                    DestTable.Rows.Add(DestRow);
                }
            }
        }


        public DataTable SelectJoinInto(String TableName, DataTable SourceTable, String FieldList, String RowFilter, String Sort)
        {
            //
            // Selects sorted and filtered values from one DataTable to another.
            // With this code, you can specify relationname.fieldname in the FieldList to include fields from
            // a parent table. The sort and the filter expressions apply only to the base table and not to related tables.
            //
            DataTable dt = CreateJoinTable(TableName, SourceTable, FieldList);
            InsertJoinInto(dt, SourceTable, FieldList, RowFilter, Sort);
            return dt;
        }

        public string GetFieldValue(DataTable dt, string searchcriteria, string fieldName)
        {
            DataTable table = this.DataTableSelect(dt, searchcriteria);
            if ((table != null) && (table.Rows.Count != 0))
            {
                return table.Rows[0][fieldName].ToString();
            }
            else
            {
                return "";
            }
        }
	}

	
}
