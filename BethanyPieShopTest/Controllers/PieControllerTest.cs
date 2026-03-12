using BethanyPieShopTest.Mock;
using BethanyShop.Controllers;
using BethanyShop.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BethanyPieShopTest.Controllers
{
    public class PieControllerTest
    {
        [Fact]
        public void ReturnsAllPies()
        {
            //arrange
            var pies = RepositoryMocks.GetPie();//لازم الاثنين عشان في الكونترولر بستعملهم
            var category = RepositoryMocks.GetCategory();

            var piecontroller = new PieController(pies.Object, category.Object);
            //act
            var result = piecontroller.List();
            //Assert
            var viewresult = Assert.IsType<ViewResult>(result);
            var pvm = Assert.IsAssignableFrom<PieListVM>(viewresult.ViewData.Model);
            Assert.Equal(2,pvm.Pies.Count());
            Assert.True(pvm.Pies.Any());

        }
    }
}
