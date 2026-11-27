using System;
using System.Collections.Generic;

namespace Pinion
{
	[Flags]
	public enum APIMethodFlags
	{
		None = 0,
		Internal = 1
	}

	[AttributeUsage(AttributeTargets.Class, Inherited = false, AllowMultiple = false)]
	public sealed class APISourceAttribute : Attribute
	{
	}

	// Use alongside [APISource]. An API source marked with APISourceReplaceAttribute replaces the listed API sources: those are excluded from compilation, init and reset.
	// Replacements cascade: if C replaces B and B replaces A, only C remains. Circular references throw an error.
	[AttributeUsage(AttributeTargets.Class, Inherited = false, AllowMultiple = false)]
	public sealed class APISourceReplaceAttribute : Attribute
	{
		private readonly Type[] replacedSources;

		public APISourceReplaceAttribute(params Type[] replacedSources)
		{
			this.replacedSources = replacedSources ?? new Type[0];
		}

		public IReadOnlyList<Type> ReplacedSources
		{
			get { return replacedSources; }
		}
	}


	[AttributeUsage(AttributeTargets.Method, Inherited = false, AllowMultiple = false)]
	public class APIMethodAttribute : Attribute
	{
		public APIMethodFlags MethodFlags { get; set; }

		public string[] Tags { get; set; }

		public bool HasFlag(APIMethodFlags flag)
		{
			return (MethodFlags & flag) == flag;
		}
	}

	[AttributeUsage(AttributeTargets.Method, Inherited = false, AllowMultiple = false)]
	public sealed class APIInternalMethodIdentifierAttribute : Attribute
	{
		private readonly string identifier;

		public APIInternalMethodIdentifierAttribute(string identifier)
		{
			this.identifier = identifier;
		}

		public string Identifier
		{
			get { return identifier; }
		}
	}

	[AttributeUsage(AttributeTargets.Method, Inherited = false, AllowMultiple = true)]
	public sealed class APICustomCompileRequiredAttribute : Attribute
	{
		public enum HandlerTypes
		{
			None,
			BeforeInstruction,
			AfterInstruction,
			ReplaceInstruction
		}

		private readonly HandlerTypes handlerType = HandlerTypes.None;
		private readonly string identifier = string.Empty;

		public APICustomCompileRequiredAttribute(string identifier, HandlerTypes handlerType)
		{
			this.identifier = identifier;
			this.handlerType = handlerType;
		}

		public HandlerTypes HandlerType
		{
			get { return handlerType; }
		}

		public string Identifier
		{
			get { return identifier; }
		}
	}

	[AttributeUsage(AttributeTargets.Method, Inherited = false, AllowMultiple = false)]
	public sealed class APICustomCompileIdentifierAttribute : Attribute
	{
		public APICustomCompileIdentifierAttribute()
		{
		}
	}


	[AttributeUsage(AttributeTargets.Method, Inherited = false, AllowMultiple = false)]
	public class APIResetAttribute : Attribute
	{
	}

	[AttributeUsage(AttributeTargets.Method, Inherited = false, AllowMultiple = false)]
	public class APIInitAttribute : Attribute
	{
	}
}
