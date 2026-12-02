import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { API_BASE_URL } from '../config/api.config';
import { Meal } from '../../share/models/meal.model';

@Injectable({ providedIn: 'root' })
export class MealService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${API_BASE_URL}/Meals`;

  getMeals(): Observable<Meal[]> {
    return this.http.get<Meal[]>(this.baseUrl);
  }

  getMealById(id: number): Observable<Meal> {
    return this.http.get<Meal>(`${this.baseUrl}/${id}`);
  }
}
