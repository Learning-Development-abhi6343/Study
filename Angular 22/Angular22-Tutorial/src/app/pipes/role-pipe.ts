import { Pipe, PipeTransform } from '@angular/core';

@Pipe({
  name: 'role',
  pure: false,
})
export class RolePipe implements PipeTransform {
  transform(value: string): string {
    const roles : Record<string, string> = {
      developer: 'Software Developer',
      designer: 'UI/UX Designer',
      manager: 'Project Manager',
    }

    return roles[value] ?? value;
  }
}
