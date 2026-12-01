// Author: Caleb
// Purpose: Lets fake repositories give entities an id, the way the database does when it saves them.

using System.Reflection;

namespace TrailKit.Tests.Fakes;

/// <summary>
/// Sets the private _id field that Rental, DepositHold and Gear keep for their database key.
/// EF Core fills it the same way when it loads or saves a row; tests have no database, so the fakes do it.
/// </summary>
public static class EntityIds
{
    /// <summary>
    /// Gives an entity an id and returns it, so it can be used inline.
    /// </summary>
    /// <typeparam name="T">The entity type.</typeparam>
    /// <param name="entity">The entity.</param>
    /// <param name="id">The id to give it.</param>
    /// <returns>The same entity.</returns>
    public static T WithId<T>(T entity, int id) where T : class
    {
        // Walk up the class hierarchy: a Tent's _id field is declared on its Gear base class.
        for (Type? type = entity.GetType(); type != null; type = type.BaseType)
        {
            FieldInfo? field = type.GetField("_id", BindingFlags.NonPublic | BindingFlags.Instance);
            if (field != null)
            {
                field.SetValue(entity, id);
                return entity;
            }
        }

        throw new InvalidOperationException($"{entity.GetType().Name} has no _id field.");
    }
}