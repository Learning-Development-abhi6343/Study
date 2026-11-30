import { Component, signal } from '@angular/core';
import { email, form, FormField, FormRoot, minLength, required } from '@angular/forms/signals';
import { Lifecycle } from '../lifecycle/lifecycle';

@Component({
  imports: [FormField, FormRoot, Lifecycle],
  selector: 'app-angular-forms',
  styleUrl: './angular-forms.css',
  templateUrl: './angular-forms.html',
})
export class AngularForms {
  profileModel = signal({
    name: '',
    email: '',
    password: '',
  });

  profileForm = form(
    this.profileModel,


    (schemaPath) => {
      required(
        schemaPath.name,
        {
          message: 'Name is required'
        }),
        required(
          schemaPath.email,
          {
            message: 'Email is required.'
          }),
        required(
          schemaPath.password,
          {
            message: 'Password is required.'
          }
        ),
        email(
          schemaPath.email,
          {
            message: 'Please enter a valid email.'
          }
        ),
        minLength(
          schemaPath.password,
          6,
          {
            message: 'Password must be at least 6 characters.'
          }
        )
    },

    {
      submission:{
        action: async (field) => {
          console.log('Form Data:', field().value());
          alert('Registration successful!');
        }
      }
    }
  );


}
