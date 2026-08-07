using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;

namespace UserControls.CoefsTableControl
{
    public class Coefs : ICollection<Coef>, INotifyPropertyChanged, INotifyCollectionChanged
    {
        private IList<Coef> _coefs = new List<Coef>();
        public Coef this[int index]
        {
            get => _coefs[index];
            set
            {
                if (_coefs[index] == value)
                {
                    return;
                }
                _coefs[index] = value;
                CoefValueChanged?.Invoke(new List<int>
                {
                    index,
                });
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        public event NotifyCollectionChangedEventHandler CollectionChanged;
        public delegate void CoefValueChangedDelegate(List<int> index);
        public CoefValueChangedDelegate CoefValueChanged;

        public int Count => _coefs.Count;

        public bool IsReadOnly => false;

        public IEnumerator<Coef> GetEnumerator() => _coefs.GetEnumerator();

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        public void Add(Coef coef)
        {
            ArgumentNullException.ThrowIfNull(coef);

            if (_coefs.Contains(coef))
            {
                throw new ArgumentException("The item already exists in the collection.", nameof(coef));
            }

            coef.PropertyChanged += CoefPropertyChanged;
            _coefs.Add(coef);
            CollectionChanged?.Invoke(this, new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Add, coef));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Count)));
            /*
            CoefValueChanged?.Invoke(new List<int>
            {
                _coefs.Count - 1
            });
            */
        }

        private void CoefPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(Coef.Value))
            {
                var index = _coefs.IndexOf((Coef)sender);
                var list = new List<int>
                {
                    index,
                };
                CoefValueChanged?.Invoke(list);
            }
        }

        public void AddRange(IList<Coef> coefs)
        {
            ArgumentNullException.ThrowIfNull(coefs);

            var addedItems = coefs.ToList();
            var startIndex = _coefs.Count;

            foreach (var coef in coefs)
            {
                if (_coefs.Contains(coef))
                {
                    throw new ArgumentException("The item already exists in the collection.", nameof(coef));
                }
            }

            foreach (var coef in coefs)
            {
                coef.PropertyChanged += CoefPropertyChanged;
                _coefs.Add(coef);
            }

            CollectionChanged?.Invoke(this, new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Add, addedItems, startIndex));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Count)));
            /*
            var index = new List<int>();
            for (int i = startIndex; i < _coefs.Count; i++)
            {
                index.Add(i);
            }
            CoefValueChanged?.Invoke(index);
            */
        }

        /*
        public void Replace(Coefs coefs)
        {
            ArgumentNullException.ThrowIfNull(coefs);

            _coefs.Clear();
            foreach (var coef in coefs)
            {
                _coefs.Add(coef);
            }
            CollectionChanged?.Invoke(this, new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Count)));
            var index = new List<int>();
            for (int i = 0; i < _coefs.Count; i++)
            {
                index.Add(i);
            }
            CoefValueChanged?.Invoke(index);
        }
        */

        public void Clear()
        {
            while (_coefs.Count > 0)
            {
                Remove(_coefs[0]);
            }
        }

        public bool Contains(Coef coef) => _coefs.Contains(coef);

        public void CopyTo(Coef[] array, int arrayIndex)
        {
            ArgumentNullException.ThrowIfNull(array);
            if (arrayIndex < 0 || arrayIndex >= array.Length)
            {
                throw new ArgumentOutOfRangeException(nameof(arrayIndex));
            }
            if (array.Length - arrayIndex < _coefs.Count)
            {
                throw new ArgumentException("The array is not large enough to hold all the items.", nameof(array));
            }

            for (int i = 0; i < _coefs.Count; i++)
            {
                array[arrayIndex + i] = _coefs[i];
            }
        }

        public bool Remove(Coef coef)
        {
            ArgumentNullException.ThrowIfNull(coef);

            var oldIndex = _coefs.IndexOf(coef);
            var removedItem = _coefs[oldIndex];

            if (_coefs.Remove(coef))
            {
                coef.PropertyChanged -= CoefPropertyChanged;
                CollectionChanged?.Invoke(this, new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Remove, removedItem, oldIndex));
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Count)));
                /*
                CoefValueChanged?.Invoke(new List<int>
                {
                    oldIndex
                });
                */
                return true;
            }
            return false;
        }

        public void RemoveRange(int index, int count)
        {
            var removedItems = _coefs.Skip(index).Take(count).ToList();
            foreach (var item in removedItems)
            {
                item.PropertyChanged -= CoefPropertyChanged;
            }

            var list = _coefs as List<Coef>;
            list.RemoveRange(index, count);

            CollectionChanged?.Invoke(this, new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Remove, removedItems, index));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Count)));
            /*
            var indexList = new List<int>();
            for (int i = 0; i < removedItems.Count; i++)
            {
                indexList.Add(index + i);
            }
            CoefValueChanged?.Invoke(indexList);
            */
        }

        public int IndexOf(Coef coef)
        {
            ArgumentNullException.ThrowIfNull(coef);

            for (int i = 0; i < _coefs.Count; i++)
            {
                if (coef == _coefs[i])
                {
                    return i;
                }
            }

            return -1;
        }
    }
}
