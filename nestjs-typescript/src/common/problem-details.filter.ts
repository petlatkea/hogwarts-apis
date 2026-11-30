import { ArgumentsHost, Catch, ExceptionFilter, HttpException, HttpStatus, Logger } from '@nestjs/common';
import type { Request, Response } from 'express';
import { STATUS_CODES } from 'node:http';

const PG_FOREIGN_KEY_VIOLATION = '23503';

/** Renders every error as RFC 9457 problem+json, matching the other backends. */
@Catch()
export class ProblemDetailsFilter implements ExceptionFilter {
  private readonly logger = new Logger(ProblemDetailsFilter.name);

  catch(exception: unknown, host: ArgumentsHost): void {
    const http = host.switchToHttp();
    const request = http.getRequest<Request>();
    const response = http.getResponse<Response>();

    const { status, detail } = this.describe(exception);

    response
      .status(status)
      .type('application/problem+json')
      .send(
        JSON.stringify({
          type: 'about:blank',
          title: STATUS_CODES[status] ?? 'Error',
          status,
          ...(detail ? { detail } : {}),
          instance: request.path,
        }),
      );
  }

  private describe(exception: unknown): { status: number; detail?: string } {
    if (exception instanceof HttpException) {
      const status = exception.getStatus();
      const body = exception.getResponse();
      if (typeof body === 'string') {
        return { status, detail: body };
      }
      // ValidationPipe puts an array of messages here.
      const message = (body as { message?: string | string[] }).message;
      return { status, detail: Array.isArray(message) ? message.join('; ') : message };
    }

    if ((exception as { code?: string } | null)?.code === PG_FOREIGN_KEY_VIOLATION) {
      return {
        status: HttpStatus.CONFLICT,
        detail:
          'The operation violates a database constraint (a referenced entity does not exist, ' +
          'or the entity is still in use).',
      };
    }

    this.logger.error(
      'Unhandled exception',
      exception instanceof Error ? exception.stack : String(exception),
    );
    return { status: HttpStatus.INTERNAL_SERVER_ERROR };
  }
}
