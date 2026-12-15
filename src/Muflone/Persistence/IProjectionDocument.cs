using System;

namespace Muflone.Persistence;

/// <summary>
///   A read model document kept in step with its aggregate stream whatever the order its events arrive in.
/// </summary>
/// <remarks>
///   Lives here, and not next to a projection store, so that documents can be declared in assemblies
///   that must not depend on a database driver.
/// </remarks>
public interface IProjectionDocument
{
	Guid Id { get; set; }

	/// <summary>The edit date of the most recent event applied. Written by the projection, not by hand.</summary>
	DateTime UpdatedAt { get; set; }

	/// <summary>The stream revision of the most recent event applied. Written by the projection, not by hand.</summary>
	long ProjectionVersion { get; set; }

	/// <summary>
	///   The last time the document was rebuilt to let in an event that arrived late. A rebuild changes the
	///   content but neither <see cref="ProjectionVersion" /> nor <see cref="UpdatedAt" />, which stay those of
	///   the most recent event: whoever watches the document for changes has to look at this too.
	/// </summary>
	DateTime RefoldedAt { get; set; }
}
