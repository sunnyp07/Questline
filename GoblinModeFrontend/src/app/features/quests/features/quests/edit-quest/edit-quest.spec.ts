import { ComponentFixture, TestBed } from '@angular/core/testing';

import { EditQuest } from './edit-quest';

describe('EditQuest', () => {
  let component: EditQuest;
  let fixture: ComponentFixture<EditQuest>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [EditQuest],
    }).compileComponents();

    fixture = TestBed.createComponent(EditQuest);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
