using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DipLab
{
    
        public interface INotify
        {
            IReadOnlyList<string> Messages { get; }

            void Send(Reservation r);
        }
  
}
