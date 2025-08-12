using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataLayer;
using DataLayer.Models;

namespace BusinessLayer
{
    public class CarBusiness:ICarBusiness
    {
        private readonly ICarRepository carRepository;
        public CarBusiness(ICarRepository carRepository)
        {
            this.carRepository = carRepository; 
        }

        public string DeleteCar(Car car)
        {
            if (carRepository.DeleteCar(car))
            {
                return "Automobil obrisan";
            }
            return "Greska";
        }

        public List<Car> GetAllSorted()
        {
            var x = from item in carRepository.GetCars()
                    orderby item.Price descending
                    select item;
            return x.ToList();
        }
    }
}
