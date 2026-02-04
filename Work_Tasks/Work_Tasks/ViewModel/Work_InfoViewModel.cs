using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Work_Tasks.ViewModel
{
    public class Work_InfoViewModel : INotifyPropertyChanged
    {
        
        //State of work date
        private int _s_id;
        public int s_id
        {
            get { return _s_id; }
            set
            {
                if (_s_id != value)
                {
                    _s_id = value;
                    OnPropertyChanged(nameof(s_id));
                }
            }
        }
        private string _s_state_date;
        public string s_state_date
        {
            get { return _s_state_date; }
            set
            {
                if (_s_state_date != value)
                {
                    _s_state_date = value;
                    OnPropertyChanged(nameof(s_state_date));
                }
            }
        }





        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}


    

