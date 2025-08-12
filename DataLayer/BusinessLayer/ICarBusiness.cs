using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataLayer.Models;

namespace BusinessLayer
{
    public interface ICarBusiness
    {
        string DeleteCar(Car car);
        List<Car> GetAllSorted();
    }
}
