# Catalyst Dapr Actors repro

Minimal classic Dapr Actor (`Dapr.Actors.AspNetCore`), run against a Diagrid
Catalyst project via `diagrid dev run`.

Every actor call fails:

```text
Dapr.DaprApiException: error invoke actor method: failed to lookup actor:
api error: code = FailedPrecondition desc = did not find address for actor 'CounterActor/foo'
```

## Reproduce

```console
diagrid login
diagrid dev run -f dev-run.yaml --project <your-project> --approve
```

```console
curl http://localhost:5002/                 # {"message":"ok"} — no Dapr call, fine
curl -i http://localhost:5002/count/foo      # 500 — actor read
curl -i -X POST http://localhost:5002/count/foo/increment  # 500 — actor write
```

## Expected exception

```console
fail: Microsoft.AspNetCore.Server.Kestrel[13]
Connection id "X", Request id "X:00000001": An unhandled exception was thrown by the application.
Dapr.DaprApiException: error invoke actor method: failed to lookup actor: api error: code = FailedPrecondition desc = did not find address for actor 'CounterActor/foo'
at Dapr.Actors.DaprHttpInteractor.SendAsyncHandleUnsuccessfulResponse(Func`1 requestFunc, String relativeUri, CancellationToken cancellationToken)
at Dapr.Actors.DaprHttpInteractor.SendAsync(Func`1 requestFunc, String relativeUri, CancellationToken cancellationToken)
at Dapr.Actors.DaprHttpInteractor.InvokeActorMethodWithRemotingAsync(ActorMessageSerializersManager serializersManager, IActorRequestMessage remotingRequestRequestMessage, CancellationToken cancellationToken)
at Dapr.Actors.Communication.Client.ActorRemotingClient.InvokeAsync(IActorRequestMessage remotingRequestMessage, CancellationToken cancellationToken)
at Dapr.Actors.Client.ActorProxy.InvokeMethodAsync(Int32 interfaceId, Int32 methodId, String methodName, IActorRequestMessageBody requestMsgBodyValue, CancellationToken cancellationToken)
at Dapr.Actors.Client.ActorProxy.ContinueWithResult[TRetval](Int32 interfaceId, Int32 methodId, Task`1 task)
```