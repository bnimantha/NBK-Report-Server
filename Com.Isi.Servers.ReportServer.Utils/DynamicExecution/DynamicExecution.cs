using System;
using System.IO;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using System.Windows.Forms;
using System.CodeDom.Compiler;
using Microsoft.CSharp;
using System.Reflection;

namespace Com.Isi.Servers.ReportServer.Utils
{
	public class DynamicExecution 
	{


		public static object ExecuteCode(string pCode, object[] pCodeParms)
		{
			string lcCode = pCode;

			// *** Must create a fully functional assembly
			lcCode = @"
			using System;
			using System.IO;
			using System.Data;
			using System.Windows.Forms;

			namespace MyNamespace {

			public class MyClass {

			public object DynamicCode(params object[] Parameters) {"  + lcCode + " }   }   }";

			ICodeCompiler loCompiler = new CSharpCodeProvider().CreateCompiler();
			CompilerParameters loParameters = new CompilerParameters();

			// *** Start by adding any referenced assemblies
			loParameters.ReferencedAssemblies.Add("System.dll");
			loParameters.ReferencedAssemblies.Add("System.Data.dll");
			loParameters.ReferencedAssemblies.Add("System.Windows.Forms.dll");

			// *** Load the resulting assembly into memory
			loParameters.GenerateInMemory = true;		
	
			//loParameters.GenerateInMemory = false;
			//loParameters.OutputAssembly = "mynamespace.dll";
	     	//File.Delete("mynamespace.dll");

			
			// *** Now compile the whole thing
			CompilerResults loCompiled = loCompiler.CompileAssemblyFromSource(loParameters,lcCode);

			if (loCompiled.Errors.HasErrors) 
			{
				string lcErrorMsg = "";

				// *** Create Error String
				lcErrorMsg = loCompiled.Errors.Count.ToString() + " Errors:";
				for (int x=0;x<loCompiled.Errors.Count;x++) 
					lcErrorMsg = lcErrorMsg  + "\r\nLine: " + loCompiled.Errors[x].Line.ToString() + " - " + 
						loCompiled.Errors[x].ErrorText;		

				MessageBox.Show(lcErrorMsg + "\r\n\r\n" + lcCode,"Compiler Demo",MessageBoxButtons.OK,MessageBoxIcon.Error);

				return null;
			}

			//this.txtAssemblyCode.Text = lcCode;

			Assembly loAssembly = loCompiled.CompiledAssembly;

			// *** Retrieve an object reference - since this object is 'dynamic' we can't explicitly
			// *** type it so it's of type Object
			object loObject  = loAssembly.CreateInstance("MyNamespace.MyClass");
			if (loObject == null) 
			{
				MessageBox.Show("Couldn't load class.");
				return null;
			}

			//object[] loCodeParms = pCodeParms;
			//object[] loCodeParms = new object[1];
			//loCodeParms[0] = "";

			try 
			{
				object loResult = loObject.GetType().InvokeMember("DynamicCode",BindingFlags.InvokeMethod,null,loObject,pCodeParms);

				//DateTime ltNow = (DateTime) loResult;
				//MessageBox.Show("Method Call Result:\r\n\r\n" + loResult.ToString(),"Compiler Demo",MessageBoxButtons.OK,MessageBoxIcon.Information);
				return loResult;
			}
			catch(Exception loError) 
			{
				MessageBox.Show(loError.Message,"Report Server",MessageBoxButtons.OK,MessageBoxIcon.Information);
				return null;
			}
		}

		public static object GetObject(string pDllName, string pClassName)
		{
			Assembly a = Assembly.LoadFrom(pDllName);
			object ob  = a.CreateInstance(pClassName);
			return ob;
		}		

		public static void CreateDll(string pDllName,string[] pCode,string[] pAsseblies)
		{
			string[] lcCode = pCode;
			ICodeCompiler loCompiler = new CSharpCodeProvider().CreateCompiler();
			CompilerParameters loParameters = new CompilerParameters();
			foreach(string s in pAsseblies) loParameters.ReferencedAssemblies.Add(s);
			loParameters.GenerateInMemory = false;
			loParameters.OutputAssembly = pDllName;
			if (File.Exists(pDllName)) File.Delete(pDllName);
			CompilerResults loCompiled = loCompiler.CompileAssemblyFromSourceBatch(loParameters,lcCode);

			if (loCompiled.Errors.HasErrors) 
			{
				string lcErrorMsg = "";

				// *** Create Error String
				lcErrorMsg = loCompiled.Errors.Count.ToString() + " Errors:";
				for (int x=0;x<loCompiled.Errors.Count;x++) 
					lcErrorMsg = lcErrorMsg  + "\r\nLine: " + loCompiled.Errors[x].Line.ToString() + " - " + 
						loCompiled.Errors[x].ErrorText;		

				MessageBox.Show(lcErrorMsg + "\r\n\r\n" + lcCode,"Report Server",MessageBoxButtons.OK,MessageBoxIcon.Error);

				return;
			}

		}


		//Object o = DynamicExecution.ExecuteCode("int c = 5; int d=10; if (c>d) return c; else return d;");
		//U.Msg(o.ToString());			


		//			object ob = DynamicExecution.GetObject("xxx.dll","Com.Isi.Client.ClientUtils.MyClass");
		//
		//			object v = ob.GetType().InvokeMember("TestM",BindingFlags.InvokeMethod,null,ob,null);


		//			string s;
		//			string[] ss=new string[2];
		//			ss[0]="System.dll";
		//			ss[1]="System.Windows.Forms.dll";
		//			s=@"
		//using System;
		//using System.IO;
		//using System.Windows.Forms;
		//
		//namespace Com.Isi.Client.ClientUtils 
		//{
		//  public class MyClass 
		//  {
		//    public object TestM()
		//    {
		//		return (object) 100;
		//    }   
		//  }    
		//}";
		//			DynamicExecution.CreateDll("xxx.dll",s,ss);
	}
	
}
