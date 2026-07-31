using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;

namespace UserControls.CoefsTableControl
{
    public class Coefs : /*ObservableObject,*/ ICollection<Coef>, INotifyPropertyChanged, INotifyCollectionChanged
    {
        private IList<Coef> _items = new List<Coef>();
        public delegate void CoefValueChangedDelegate(Coef coef);
        public CoefValueChangedDelegate CoefValueChanged;

        public event PropertyChangedEventHandler PropertyChanged;
        public event NotifyCollectionChangedEventHandler CollectionChanged;

        //public delegate void NumOfCoefsChangedDelegate();
        //public NumOfCoefsChangedDelegate NumOfCoefsChanged;

        public int Count => _items.Count;

        public bool IsReadOnly => false;

        //public Coefs() => _items.CollectionChanged += ValueCollectionChanged;

        /*
        private void ValueCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            // Auto Index Numbering
            for (int i = 0; i < _items.Count; i++)
            {
                _items[i].PropertyChanged -= ItemPropertyChanged;
                _items[i].Index = i;
                _items[i].PropertyChanged += ItemPropertyChanged;
            }

            if (e.Action == NotifyCollectionChangedAction.Remove)
            {
                foreach (Coef item in e.OldItems)
                {
                    item.PropertyChanged -= ItemPropertyChanged;
                }
            }

            NumOfCoefsChanged?.Invoke();
        }*/

        /*
        private void ItemPropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
            => CoefValueChanged?.Invoke((Coef)sender);
        */
        public IEnumerator<Coef> GetEnumerator()
        {
            return _items.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        public void Add(Coef item)
        {
            item.PropertyChanged += ItemPropertyChanged;
            _items.Add(item);
            //CollectionChanged?.Invoke(this, new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Add, _items, _items.Count - 1));
            //PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Count)));
        }

        private void ItemPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            CoefValueChanged?.Invoke((Coef)sender);
        }

        public void Clear()
        {
            while (_items.Count > 0)
            {
                Remove(_items[0]);
            }
        }

        public bool Contains(Coef item)
        {
            return _items.Contains(item);
        }

        public void CopyTo(Coef[] array, int arrayIndex)
        {
            throw new System.NotImplementedException();
        }

        public bool Remove(Coef item)
        {
            item.PropertyChanged -= ItemPropertyChanged;
            return _items.Remove(item);
        }
    }
}
