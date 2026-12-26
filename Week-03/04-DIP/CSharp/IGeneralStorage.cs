using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DipLab
{
    public interface IGeneralStorage
    {
        IReadOnlyList<Reservation> Rows();
        int Count();
        void Save(Reservation r);
    }
}
