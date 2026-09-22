import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CreateQuest } from './create-quest';

describe('CreateQuest', () => {
  let component: CreateQuest;
  let fixture: ComponentFixture<CreateQuest>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CreateQuest],
    }).compileComponents();

    fixture = TestBed.createComponent(CreateQuest);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
