using System;

namespace PersonDemo
{
    public sealed class Person
    {
        public string FirstName { get; }
        public string LastName { get; }

        public string FullName => $"{FirstName} {LastName}";

        public Person(string firstName, string lastName)
        {
            if (string.IsNullOrWhiteSpace(firstName))
                throw new ArgumentException("First name must not be empty.", nameof(firstName));
            if (string.IsNullOrWhiteSpace(lastName))
                throw new ArgumentException("Last name must not be empty.", nameof(lastName));

            FirstName = firstName;
            LastName = lastName;
        }

        public override string ToString() => FullName;
    }
}