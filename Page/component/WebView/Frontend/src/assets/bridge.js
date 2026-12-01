// 只传递字符串/JSON，不暴露宿主对象；Windows/Linux 由控件提供相同的消息形状。
const channel = window.chrome?.webview;
const listeners = new Set();
export const hasBridge = !!channel;
export function send(value) { channel?.postMessage(value); }
export function subscribe(callback) { listeners.add(callback); return () => listeners.delete(callback); }
channel?.addEventListener('message', event => {
  window.lastHostMessage = event.data;
  for (const callback of listeners) callback(event.data);
  send({ type: 'project-host-ack', path: location.pathname, received: event.data });
});
