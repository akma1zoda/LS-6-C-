using Domain;

namespace Infrastructure.Services;

public class StudentService
{
    private List<Student> students = []; 

    public List<Student> GetAll()
    {
        return students;
    }

    public void Create(Student student)
    {
        students.Add(student);
    }

    public void Update(Student student) 
    {
        foreach (var item in students) 
        {
            if (item.id == student.id)
            {
                item.firstName = student.firstName;
                item.lastName = student.lastName;
                item.birthDate = student.birthDate;
                item.adress = student.adress;
                return;
            }
        }
    }

    public void Delete(int id)
    {
        foreach (var item in students)
        {
            if (item.id == id)
            {
                students.Remove(item);
                return;
            }
        }
    }
}


public class TeacherService
{
    private List<Teacher> teachers = []; 

    public List<Teacher> GetAll()
    {
        return teachers;
    }

    public void Create(Teacher teacher)
    {
        teachers.Add(teacher);
    }

    public void Update(Teacher teacher) 
    {
        foreach (var item in teachers) 
        {
            if (item.id == teacher.id)
            {
                item.firstName = teacher.firstName;
                item.lastName = teacher.lastName;
                item.position = teacher.position;
                item.experienceAmount = teacher.experienceAmount;
                return;
            }
        }
    }

    public void Delete(int id)
    {
        foreach (var item in teachers)
        {
            if (item.id == id)
            {
                teachers.Remove(item);
                return;
            }
        }
    }
}



