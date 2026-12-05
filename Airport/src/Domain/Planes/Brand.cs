using Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Planes
{
    public class Brand : ValueObject
    {
        public string Name { get; }

        private Brand(string name)
        {
            Name = name;
        }
        public static Brand From(string name) => new(name);

        public override string ToString() => Name;

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return Name;
        }
    }
}
