import { Component } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { ApplicationService } from '../../services/application.service';

@Component({
  selector: 'app-apply-flow',
  templateUrl: './apply-flow.component.html',
  styleUrls: ['./apply-flow.component.css']
})
export class ApplyFlowComponent {
  currentStep = 1;
  emailForm: FormGroup;
  otpForm: FormGroup;
  isLoading = false;
  error: string | null = null;
  userEmail = '';

  constructor(private fb: FormBuilder, private applicationService: ApplicationService) {
    this.emailForm = this.fb.group({
      email: ['', [Validators.required, Validators.email]]
    });

    this.otpForm = this.fb.group({
      otp1: ['', Validators.required],
      otp2: ['', Validators.required],
      otp3: ['', Validators.required],
      otp4: ['', Validators.required],
      otp5: ['', Validators.required],
      otp6: ['', Validators.required],
    });
  }

  onNext() {
    if (this.emailForm.valid) {
      this.isLoading = true;
      this.error = null;
      this.userEmail = this.emailForm.value.email;
      this.applicationService.startApplication(this.userEmail).subscribe({
        next: (response) => {
          console.log('Verification code sent (mock):', response);
          this.currentStep = 2;
          this.isLoading = false;
        },
        error: (err) => {
          this.error = 'Failed to start application. Please try again.';
          this.isLoading = false;
          console.error(err);
        }
      });
    }
  }

  onVerify() {
    if (this.otpForm.valid) {
        const otp = Object.values(this.otpForm.value).join('');
        this.isLoading = true;
        this.error = null;
        this.applicationService.verifyCode(this.userEmail, otp).subscribe({
            next: (response) => {
                console.log('Verification successful:', response);
                // Navigate to the next step of the application
                this.currentStep = 3; // Or navigate to a new route
                this.isLoading = false;
            },
            error: (err) => {
                this.error = 'Invalid or expired code. Please try again.';
                this.isLoading = false;
                console.error(err);
            }
        });
    }
  }

  onCancel() {
    this.currentStep = 1;
    this.emailForm.reset();
    this.otpForm.reset();
  }

  // Handle OTP input and auto-focus
  onKeyUp(event: KeyboardEvent, nextInput: HTMLInputElement | null) {
    const input = event.target as HTMLInputElement;
    if (input.value.length === 1 && nextInput) {
      nextInput.focus();
    }
  }
}