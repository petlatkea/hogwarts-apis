<?php

declare(strict_types=1);

namespace App\Http\Controllers;

use App\Exceptions\ResourceNotFoundException;
use App\Http\Requests\CourseRequest;
use App\Repositories\CourseRepository;
use App\Repositories\StudentRepository;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Response;

final class CourseController extends Controller
{
    public function __construct(
        private readonly CourseRepository $courses,
        private readonly StudentRepository $students,
    ) {
    }

    public function index(): JsonResponse
    {
        return response()->json($this->courses->findAll());
    }

    public function show(int $id): JsonResponse
    {
        $course = $this->courses->find($id) ?? throw ResourceNotFoundException::for('Course', $id);

        return response()->json($course);
    }

    public function store(CourseRequest $request): JsonResponse
    {
        $course = $this->courses->create($request->validated());

        return response()->json($course, 201, ['Location' => "/api/courses/{$course->id}"]);
    }

    public function update(CourseRequest $request, int $id): JsonResponse
    {
        $course = $this->courses->update($id, $request->validated())
            ?? throw ResourceNotFoundException::for('Course', $id);

        return response()->json($course);
    }

    public function destroy(int $id): Response
    {
        if (! $this->courses->delete($id)) {
            throw ResourceNotFoundException::for('Course', $id);
        }

        return response()->noContent();
    }

    public function addStudent(int $courseId, int $studentId): Response
    {
        if (! $this->courses->exists($courseId)) {
            throw ResourceNotFoundException::for('Course', $courseId);
        }
        if (! $this->students->exists($studentId)) {
            throw ResourceNotFoundException::for('Student', $studentId);
        }

        $this->courses->addStudent($courseId, $studentId);

        return response()->noContent();
    }

    public function removeStudent(int $courseId, int $studentId): Response
    {
        if (! $this->courses->removeStudent($courseId, $studentId)) {
            throw new ResourceNotFoundException("Student {$studentId} is not enrolled in course {$courseId}");
        }

        return response()->noContent();
    }
}
