import { TestBed } from '@angular/core/testing';
import { of } from 'rxjs';
import { AppComponent } from './app.component';
import { ApiService } from './core/api.service';

describe('AppComponent', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AppComponent],
      providers: [
        {
          provide: ApiService,
          useValue: {
            listProviders: () => of([]),
            health: () => of({ status: 'Healthy' }),
            listJobs: () => of([]),
            getJob: () => of(null),
            createJob: () => of(null),
            generateSummary: () => of(null)
          }
        }
      ]
    }).compileComponents();
  });

  it('creates the clinical ASR shell', () => {
    const fixture = TestBed.createComponent(AppComponent);
    expect(fixture.componentInstance).toBeTruthy();
  });

  it('starts with no selected job', () => {
    const fixture = TestBed.createComponent(AppComponent);
    expect(fixture.componentInstance.selected()).toBeNull();
  });
});
