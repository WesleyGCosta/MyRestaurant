import { Service, signal } from '@angular/core';
import { ToastsModel } from '../models/toasts.model';


@Service()
export class ToastsService {

    private readonly timers = new Map<string, ReturnType<typeof setTimeout>>();
    private readonly _messages = signal<ToastsModel[]>([]);
    readonly messages = this._messages.asReadonly();

    success(message: string, duration = 4000) {
        this.add({ type: "success", message }, duration)
    }

    error(message: string, duration = 6000) {
        this.add({ type: 'error', message }, duration);
    }

    warning(message: string, duration = 6000) {
        this.add({ type: 'warning', message }, duration);
    }

    info(message: string, duration = 0) {
        this.add({ type: 'info', message }, duration);
    }


    private add(toast: Omit<ToastsModel, 'id'>, duration: number) {
        const id = crypto.randomUUID();
        this._messages.update(list => [...list, { ...toast, id }]);

        if (duration > 0) {
            const timer = setTimeout(() => this.remove(id), duration)
            this.timers.set(id, timer)
        }

    }

    public remove(id: string) {
        const timer = this.timers.get(id);
        if (timer) {
            clearTimeout(timer)
            this.timers.delete(id)
        }
        this._messages.update(list => list.filter(t => t.id !== id));
    }

}
