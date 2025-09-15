import { AbstractControl, ValidationErrors, ValidatorFn } from "@angular/forms";

export function passwordMatchvalidator(): ValidatorFn {
  return (control: AbstractControl): ValidationErrors | null => {
    return control.parent?.get('password')?.value === control.value ? null : {passwordMatch: true};
  };
}
