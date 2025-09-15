import { AbstractControl, ValidationErrors, ValidatorFn, Validators } from "@angular/forms";

export function dateValidator(): ValidatorFn {
  return (control: AbstractControl): ValidationErrors | null => {
    if(control.value < (new Date()).toISOString().substring(0,16)){
        return {dateNotValid: true};
    }

    return null;;
  };
}
