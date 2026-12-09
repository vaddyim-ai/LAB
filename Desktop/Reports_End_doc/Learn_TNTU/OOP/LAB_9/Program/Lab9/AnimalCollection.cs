using System;
using System.Collections;

namespace Lab9
{
    public class AnimalCollection : IEnumerable
    {
        private Animal[] _animals;

        public AnimalCollection(Animal[] animals)
        {
            _animals = animals;
        }

        public void SortByWeight()
        {
            Array.Sort(_animals); // використовує IComparable (CompareTo)
        }

        public void Sort(IComparer comparer)
        {
            Array.Sort(_animals, comparer); // використовує IComparer
        }

        public IEnumerator GetEnumerator()
        {
            return _animals.GetEnumerator();
        }
    }
}