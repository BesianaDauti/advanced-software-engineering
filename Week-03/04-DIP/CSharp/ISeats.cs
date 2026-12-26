using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DipLab
{
    public interface ISeats
    {
        public bool Available(Course course);
        public void Take(Course course);
    }
}
