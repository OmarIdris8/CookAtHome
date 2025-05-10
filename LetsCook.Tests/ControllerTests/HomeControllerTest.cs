using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LetsCook.Controllers;
using Microsoft.AspNetCore.Mvc;

namespace LetsCook.Tests.ControllerTests
{
    public class HomeControllerTest
    {
        public void IndexReturnView()
        {
            var controller = new HomeController();
            var result = controller.Index();

            Assert.IsType<ViewResult>(result);
        }
    }
}
