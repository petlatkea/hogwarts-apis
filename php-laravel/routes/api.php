<?php

use App\Http\Controllers\CourseController;
use App\Http\Controllers\HouseController;
use App\Http\Controllers\StudentController;
use App\Http\Controllers\TeacherController;
use Illuminate\Support\Facades\Route;

// Must come before the routes are defined. Non-numeric ids do not match any route (404).
Route::pattern('id', '[0-9]+');
Route::pattern('courseId', '[0-9]+');
Route::pattern('studentId', '[0-9]+');

Route::get('houses', [HouseController::class, 'index']);
Route::get('houses/{id}', [HouseController::class, 'show']);

Route::apiResource('teachers', TeacherController::class)->parameters(['teachers' => 'id']);
Route::apiResource('students', StudentController::class)->parameters(['students' => 'id']);
Route::apiResource('courses', CourseController::class)->parameters(['courses' => 'id']);

Route::put('courses/{courseId}/students/{studentId}', [CourseController::class, 'addStudent']);
Route::delete('courses/{courseId}/students/{studentId}', [CourseController::class, 'removeStudent']);
