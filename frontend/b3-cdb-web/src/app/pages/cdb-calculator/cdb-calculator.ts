import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

import { CdbService }
from '../../services/cdb.service';

import { CdbResponse }
from '../../models/cdb-response';

@Component({
  selector: 'app-cdb-calculator',

  standalone: true,

  imports: [
    CommonModule,
    FormsModule
  ],

  templateUrl:
    './cdb-calculator.html',

  styleUrl:
    './cdb-calculator.css',
})
export class CdbCalculator {

  initialValue = 0;

  months = 0;

  result?: CdbResponse;

  errorMessage = '';

constructor(
  private readonly cdbService:
  CdbService
) {}

  calculate(): void {

    // Prevent invalid submit
    if (
      this.initialValue <= 0 ||
      this.months <= 1
    ) {

      this.result =
        undefined;

      return;
    }

    this.errorMessage = '';

    this.cdbService
      .calculate({
        initialValue:
          this.initialValue,

        months:
          this.months
      })
      .subscribe({

        next: (
          response
        ) => {

          this.result =
            response;
        },

        error: (
          error
        ) => {

          this.result =
            undefined;

          this.errorMessage =
            error.error?.error ??
            'Unexpected error.';
        }
      });
  }
}