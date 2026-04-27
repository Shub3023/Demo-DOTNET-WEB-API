
using demo.Data;
using DemoApp.Data;
using DemoApp.Models;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DemoApp.Controller
{
    [Route("api/stud")]
    [ApiController]
    public class StudentController : ControllerBase
    {

        private readonly CollegeDBContext _dbContext;

        public StudentController(CollegeDBContext dbContext)
        {
            _dbContext = dbContext;
        }
        [HttpGet]
        [Route("All", Name = "GetAllStudent")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<StudentDTO>>> GetStudent()
        {

            //using LINQ Query
            var students = await _dbContext.Students.Select(s => new StudentDTO()
            {
                Id = s.Id,
                Name = s.Name,
                Address = s.Address,
                Email = s.Email,
                DOB = s.DOB

            }).ToListAsync();
            return Ok(students);
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [Route("{id:int}", Name = "GetStudentById")]
        public async Task<ActionResult<StudentDTO>> GetStudentById(int id)
        {
            if (id <= 0)
            {
                return BadRequest();
            }
            var student = await _dbContext.Students.Where(n => n.Id == id).FirstOrDefaultAsync();
            if (student == null)
                return NotFound($"Student is {id} null");

            var studentDTO = new StudentDTO
            {
                Id = student.Id,
                Name = student.Name,
                Address = student.Address,
                Email = student.Email
            };
            return Ok(studentDTO);

        }
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [Route("{name:alpha}", Name = "GetStudentByName")]
        public async Task<ActionResult<StudentDTO>> GetStudentByName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return BadRequest();

            var student =await _dbContext.Students
                .FirstOrDefaultAsync(n => n.Name != null && n.Name.ToLower() == name.ToLower());

            if (student == null)
                return NotFound($"Student {name} not found");

            var studentDTO = new StudentDTO
            {
                Id = student.Id,
                Name = student.Name,
                Address = student.Address,
                Email = student.Email
            };
            return Ok(studentDTO);
        }

        [HttpDelete]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [Route("{id}", Name = "DeleteStudentById")]
        public async Task<ActionResult<bool>> DeleteStudent(int id)
        {
            if (id <= 0)
            {
                return BadRequest();
            }
            var student = await _dbContext.Students.Where(n => n.Id == id).FirstOrDefaultAsync();
            if (student == null)
                return NotFound($"student is not found with {id} id");
            _dbContext.Students.Remove(student);
            _dbContext.SaveChanges();
            return true;
        }

        [HttpPost]
        [Route("Create")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<StudentDTO>> CreateStudent([FromBody] StudentDTO model)
        {
            //if (!ModelState.IsValid)
            //    return BadRequest(ModelState);


            //int newId = _dbContext.Students.LastOrDefault().Id + 1;
            if (model == null)
                return BadRequest();
            //if (model.AdmissionDate < DateTime.Now)
            //{
            //    //return BadRequest();
            //    ModelState.AddModelError("Admission Error", "Admission date greater than or equal to today's date");
            //    return BadRequest(ModelState);
            //}
            Student modelstudent = new Student
            {
                //Id = newId,
                Name = model.Name,
                Address = model.Address,
                Email = model.Email,
                DOB = model.DOB
            };
            await _dbContext.Students.AddAsync(modelstudent);
            await _dbContext.SaveChangesAsync();
            model.Id = modelstudent.Id;

            return CreatedAtRoute("GetStudentById", new { id = model.Id }, model);
        }
        [HttpPut]
        [Route("Update")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult> UpdateStudent([FromBody] StudentDTO model)
        {
            if (model == null || model.Id <= 0)
                return BadRequest();
            var existingStudent = _dbContext.Students.AsNoTracking().Where(s => s.Id == model.Id).FirstOrDefault();
            if (existingStudent == null)
                return NotFound();
            var newRecord = new Student()
            {
                Id = existingStudent.Id,
                Name = model.Name,
                Email = model.Email,
                Address = model.Address,
                DOB = model.DOB
            };
            //existingStudent.Name = model.Name;
            //existingStudent.Address = model.Address;
            //existingStudent.Email = model.Email;
            _dbContext.Update(newRecord);

            await _dbContext.SaveChangesAsync();
            return NoContent();
        }
        //}

        [HttpPatch]
        [Route("{id:int}/PartialUpdate")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult> PartialUpdateStudent(int id, [FromBody] JsonPatchDocument<StudentDTO> patchDocument)
        {
            if (patchDocument == null)
                return BadRequest();
            var existingStudent = await _dbContext.Students.Where(s => s.Id == id).FirstOrDefaultAsync();
            if (existingStudent == null)
                return NotFound();
            var studentDTO = new StudentDTO
            {
                Id = existingStudent.Id,
                Name = existingStudent.Name,
                Address = existingStudent.Address,
                Email = existingStudent.Email
            };
            patchDocument.ApplyTo(studentDTO, ModelState);
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            existingStudent.Id = studentDTO.Id;
            existingStudent.Name = studentDTO.Name;
            existingStudent.Address = studentDTO.Address;
            existingStudent.Email = studentDTO.Email;
            await _dbContext.SaveChangesAsync();
            return NoContent();
        }

    }

}
