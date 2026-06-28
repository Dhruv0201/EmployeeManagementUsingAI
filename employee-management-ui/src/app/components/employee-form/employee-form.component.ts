import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators, FormGroup } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { EmployeeService } from '../../services/employee.service';

@Component({
  selector: 'app-employee-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './employee-form.component.html',
  styleUrls: ['./employee-form.component.css']
})
export class EmployeeFormComponent implements OnInit {
  isEditMode = false;
  employeeId: number | null = null;

  employeeForm!: FormGroup;

  constructor(
    private fb: FormBuilder,
    private employeeService: EmployeeService,
    private route: ActivatedRoute,
    private router: Router
  ) {
    this.employeeForm = this.fb.group({
      firstName: ['', Validators.required],
      lastName: ['', Validators.required],
      email: ['', [Validators.required, Validators.email]],
      phone: [''],
      department: ['']
    });
  }

  ngOnInit(): void {
    const idParam = this.route.snapshot.paramMap.get('id');
    if (idParam) {
      this.isEditMode = true;
      this.employeeId = +idParam;
      this.employeeService.getById(this.employeeId).subscribe({
        next: emp => this.employeeForm.patchValue(emp)
      });
    }
  }

  onSubmit(): void {
    if (this.employeeForm.invalid) return;

    const formValue = this.employeeForm.value as any;

    if (this.isEditMode && this.employeeId) {
      this.employeeService.update(this.employeeId, { ...formValue, employeeId: this.employeeId }).subscribe({
        next: () => this.router.navigate(['/dashboard'])
      });
    } else {
      this.employeeService.create(formValue).subscribe({
        next: () => this.router.navigate(['/dashboard'])
      });
    }
  }

  onCancel(): void {
    this.router.navigate(['/dashboard']);
  }
}