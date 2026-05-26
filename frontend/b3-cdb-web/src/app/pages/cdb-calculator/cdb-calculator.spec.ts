import {
  ComponentFixture,
  TestBed
} from '@angular/core/testing';

import {
  FormsModule
} from '@angular/forms';

import {
  provideHttpClient
} from '@angular/common/http';

import {
  provideHttpClientTesting
} from '@angular/common/http/testing';

import {
  CdbCalculator
} from './cdb-calculator';

describe(
  'CdbCalculator',
  () => {

    let component:
      CdbCalculator;

    let fixture:
      ComponentFixture<
        CdbCalculator
      >;

    beforeEach(
      async () => {

        await TestBed
          .configureTestingModule({

            imports: [
              CdbCalculator,
              FormsModule
            ],

            providers: [
              provideHttpClient(),
              provideHttpClientTesting()
            ]
          })
          .compileComponents();

        fixture =
          TestBed
            .createComponent(
              CdbCalculator
            );

        component =
          fixture.componentInstance;

        fixture
          .detectChanges();
      });

    it(
      'should create',
      () => {

        expect(component)
          .toBeTruthy();
      });

    it(
      'should disable calculate button for invalid values',
      () => {

        component
          .initialValue = 0;

        component
          .months = 1;

        fixture
          .detectChanges();

        const button =
          fixture
            .nativeElement
            .querySelector(
              'button'
            );

        expect(
          button.disabled
        )
          .toBeTruthy();
      });
  });