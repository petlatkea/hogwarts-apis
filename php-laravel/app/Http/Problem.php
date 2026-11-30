<?php

declare(strict_types=1);

namespace App\Http;

use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Symfony\Component\HttpFoundation\Response;

/** Builds RFC 9457 problem+json responses (same shape as the other backends). */
final class Problem
{
    public static function response(int $status, ?string $detail, Request $request): JsonResponse
    {
        $body = [
            'type' => 'about:blank',
            'title' => Response::$statusTexts[$status] ?? 'Error',
            'status' => $status,
        ];

        if ($detail !== null && $detail !== '') {
            $body['detail'] = $detail;
        }

        $body['instance'] = '/'.$request->path();

        return response()->json(
            $body,
            $status,
            ['Content-Type' => 'application/problem+json'],
            JSON_UNESCAPED_SLASHES,
        );
    }
}
