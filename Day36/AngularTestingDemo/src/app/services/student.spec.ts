import { TestBed } from '@angular/core/testing';
import { StudentService } from './student';

describe('StudentService', () => {
  let service: StudentService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(StudentService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('should return all students', () => {
    const students = service.getStudents();

    expect(students.length).toBe(3);
    expect(students[0].name).toBe('Arun');
  });

  it('should return student count', () => {
    const count = service.getStudentCount();

    expect(count).toBe(3);
  });

  it('should return student name asynchronously', async () => {
    const name = await service.getStudentAsync();

    expect(name).toBe('Arun');
  });

  // promise success test case
  it('should return student when ID exists', async () => {
    const student = await service.getStudentByIdAsync(101);

    expect(student.name).toBe('Arun');
  });

  // promise failure test case
  it('should reject when student does not exist', async () => {
    await expectAsync(service.getStudentByIdAsync(999)).toBeRejectedWith('Student not found');
  });
});
