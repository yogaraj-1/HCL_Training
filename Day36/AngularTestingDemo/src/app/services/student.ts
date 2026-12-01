import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root',
})
export class StudentService {
  getStudents(): { id: number; name: string; department: string }[] {
    return [
      { id: 101, name: 'Arun', department: 'CSE' },
      { id: 102, name: 'Kumar', department: 'ECE' },
      { id: 103, name: 'Priya', department: 'IT' },
    ];
  }

  getStudentCount(): number {
    return this.getStudents().length;
  }

  getStudentAsync(): Promise<string> {
    return Promise.resolve('Arun');
  }

  getStudentByIdAsync(id: number): Promise<any> {
    if (id === 101) {
      return Promise.resolve({
        id: 101,
        name: 'Arun',
        department: 'CSE',
      });
    }

    return Promise.reject('Student not found');
  }
}
