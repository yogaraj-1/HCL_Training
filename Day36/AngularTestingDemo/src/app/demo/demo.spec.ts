import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Demo } from './demo';

describe('Demo', () => {
  let component: Demo;
  let fixture: ComponentFixture<Demo>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Demo],
    }).compileComponents();

    fixture = TestBed.createComponent(Demo);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should have name property initialized to "Rajadurai"', () => {
    expect(component.name).toBe('Rajadurai');
  });

  it('should have arr property initialized with correct values', () => {
    expect(component.arr).toEqual(['Angular', 'React', 'Vue', 'Svelte']);
  });

  it('should have name property initialized to "Rajadurai"', () => {
    expect(component.age).not.toBe(29);
  });

  it('should have data property initialized with correct values', () => {
    expect(component.data).toEqual({name: 'Rajadurai', age: 25, city: 'Chennai'});
  });
});
