/** Yükleniyor / hata / boş durum mesajı. */
export default function StatusMessage({ type = 'info', title, message, onRetry }) {
  return (
    <div className={`status status--${type}`} role={type === 'error' ? 'alert' : 'status'}>
      {type === 'loading' && <span className="status__spinner" aria-hidden="true" />}
      <div>
        {title && <div className="status__title">{title}</div>}
        {message && <div className="status__message">{message}</div>}
        {onRetry && (
          <button type="button" className="button" onClick={onRetry}>
            Tekrar dene
          </button>
        )}
      </div>
    </div>
  )
}
