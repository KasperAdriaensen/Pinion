using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace Pinion.Documentation
{
	[AttributeUsage(AttributeTargets.Class, Inherited = false, AllowMultiple = false)]
	public class DocSourceDisplayNameAttribute : Attribute
	{
		readonly string displayName;

		public DocSourceDisplayNameAttribute(string displayName)
		{
			this.displayName = displayName;
		}

		public string DisplayName
		{
			get { return displayName; }
		}
	}

	[AttributeUsage(AttributeTargets.Method, Inherited = false, AllowMultiple = false)]
	public class DocMethodHideAttribute : Attribute
	{
		public DocMethodHideAttribute()
		{

		}
	}

	[AttributeUsage(AttributeTargets.Method, Inherited = false, AllowMultiple = false)]
	public class DocMethodExtraDocumentationRequired : Attribute
	{
		readonly string documentationGeneratorMethodName;

		public DocMethodExtraDocumentationRequired(string documentationGeneratorMethodName)
		{
			this.documentationGeneratorMethodName = documentationGeneratorMethodName;
		}

		public string DocumentationGeneratorMethodName
		{
			get { return documentationGeneratorMethodName; }
		}
	}

	[AttributeUsage(AttributeTargets.Method, Inherited = false, AllowMultiple = false)]
	public class DocMethodExtraDocumentationGenerator : Attribute
	{
		public DocMethodExtraDocumentationGenerator()
		{

		}
	}
}

namespace Pinion.Documentation.Internal
{
	[AttributeUsage(AttributeTargets.Method, Inherited = false, AllowMultiple = false)]
	public class DocMethodOperatorReplaceAttribute : Attribute
	{
		readonly string operatorString;

		public DocMethodOperatorReplaceAttribute(string operatorString)
		{
			this.operatorString = operatorString;
		}

		public string OperatorString
		{
			get { return operatorString; }
		}
	}
}