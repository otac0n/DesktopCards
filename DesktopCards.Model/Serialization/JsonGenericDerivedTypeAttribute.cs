namespace DesktopCards.Model.Serialization
{
    using System;
    using System.Text.Json.Serialization;

    /// <summary>
    /// When placed on a type declaration, indicates that the specified subtype should be opted into polymorphic serialization.
    /// </summary>
    /// <remarks>
    /// Initializes a new instance of the <see cref="JsonGenericDerivedTypeAttribute"/> class.
    /// </remarks>
    /// <param name="derivedType">A derived type that should be supported in polymorphic serialization of the declared base type.</param>
    /// <param name="typeDiscriminator">The type discriminator identifier to be used for the serialization of the subtype.</param>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Interface, AllowMultiple = true, Inherited = false)]
    public class JsonGenericDerivedTypeAttribute(Type derivedType, string typeDiscriminator) : JsonAttribute
    {
        /// <summary>
        /// Gets a derived type that should be supported in polymorphic serialization of the declared base type.
        /// </summary>
        public Type DerivedType { get; } = derivedType;

        /// <summary>
        /// Gets the type discriminator identifier to be used for the serialization of the subtype.
        /// </summary>
        public string TypeDiscriminator { get; } = typeDiscriminator;
    }
}
