import { AbstractControl, FormGroup, ValidationErrors, ValidatorFn, Validators } from "@angular/forms";

export function selectOrganisationValidator(): ValidatorFn {
    return (control: AbstractControl): ValidationErrors | null => {
        return null;
        /*if (!control.parent) {
            return null;
        }
        return control.parent?.get('other')?.value === true ? null : Validators.required(control);*/
    };
}

export function nameOrganisationValidator(): ValidatorFn {
    return (control: AbstractControl): ValidationErrors | null => {
        if (!control.parent) {
            return null;
        }
        return control.parent?.get('other')?.value === true ? Validators.required(control) : null;
    };
}

export function activiteOrganisationValidator(): ValidatorFn {
    return (control: AbstractControl): ValidationErrors | null => {
        if (!control.parent) {
            return null;
        }
        return control.parent?.get('other')?.value === true ? Validators.required(control) : null;
    };
}

export function emailOrganisationValidator(): ValidatorFn {
    return (control: AbstractControl): ValidationErrors | null => {
        if (!control.parent) {
            return null;
        }
        return control.parent?.get('other')?.value === true ? Validators.required(control) || Validators.email(control) : null;
    };
}

export function addressOrganisationValidator(): ValidatorFn {
    return (control: AbstractControl): ValidationErrors | null => {
        if (!control.parent) {
            return null;
        }
        return control.parent?.get('other')?.value === true ? Validators.required(control) : null;
    };
}

export function phoneOrganisationValidator(): ValidatorFn {
    return (control: AbstractControl): ValidationErrors | null => {
        if (!control.parent) {
            return null;
        }
        return control.parent?.get('other')?.value === true ? Validators.required(control) : null;
    };
}

export function geolocalisationOrganisationValidator(): ValidatorFn {
    return (control: AbstractControl): ValidationErrors | null => {
        if (!control.parent) {
            return null;
        }
        return control.parent?.get('other')?.value === true ? Validators.required(control) : null;
    };
}

