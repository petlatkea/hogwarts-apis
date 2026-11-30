<?php

declare(strict_types=1);

namespace App\Http\Controllers;

use App\Exceptions\ResourceNotFoundException;
use App\Http\Requests\StudentRequest;
use App\Repositories\StudentRepository;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Response;

final class StudentController extends Controller
{
    public function __construct(private readonly StudentRepository $students)
    {
    }

    public function index(): JsonResponse
    {
        return response()->json($this->students->findAll());
    }

    public function show(int $id): JsonResponse
    {
        $student = $this->students->find($id) ?? throw ResourceNotFoundException::for('Student', $id);

        return response()->json($student);
    }

    public function store(StudentRequest $request): JsonResponse
    {
        $student = $this->students->create($request->validated());

        return response()->json($student, 201, ['Location' => "/api/students/{$student->id}"]);
    }

    public function update(StudentRequest $request, int $id): JsonResponse
    {
        $student = $this->students->update($id, $request->validated())
            ?? throw ResourceNotFoundException::for('Student', $id);

        return response()->json($student);
    }

    public function destroy(int $id): Response
    {
        if (! $this->students->delete($id)) {
            throw ResourceNotFoundException::for('Student', $id);
        }

        return response()->noContent();
    }
}
