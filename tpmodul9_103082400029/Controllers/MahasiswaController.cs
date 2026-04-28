using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace tpmodul9_103082400029.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MahasiswaController : ControllerBase
    {
        private static List<Mahasiswa> mahasiswaList = new List<Mahasiswa>
        {
            //Kelompok
            new Mahasiswa { Nama = "Debby", Nim = "103082400029" },
            new Mahasiswa { Nama = "Miratun", Nim = "103082400001" },
            new Mahasiswa { Nama = "Amanda", Nim = "103082400039" },
            new Mahasiswa { Nama = "Alvan", Nim = "103082400009" }
        };

        [HttpGet]
        public ActionResult<List<Mahasiswa>> GetAll()
        {
            return mahasiswaList;
        }

        [HttpGet("{index}")]
        public ActionResult<Mahasiswa> GetByIndex(int index)
        {
            return mahasiswaList[index];
        }

        [HttpPost]
        public ActionResult AddMahasiswa(Mahasiswa mhs)
        {
            mahasiswaList.Add(mhs);
            return Ok();
        }

        [HttpDelete("{index}")]
        public ActionResult Delete(int index)
        {
            mahasiswaList.RemoveAt(index);
            return Ok();
        }
    }
}