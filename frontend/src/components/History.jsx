
function History({ history }) {
  return (
    <aside className="sidebar">
      <div className="sidebar-header">
        <h2>History</h2>
      </div>

      <div className="history-list">
        {history.length === 0 ? (
          <p>No requests yet</p>
        ) : (
          history.map((request) => (
            <div className="history-item" key={request.id}>
              <span className="history-method">{request.method}</span>
              <span className="history-url">{request.url}</span>
              <span className="history-status">{request.statusCode}</span>
            </div>
          ))
        )}
      </div>
    </aside>
  )
}

export default History
