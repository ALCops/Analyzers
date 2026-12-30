enum 50100 "My Reason"
{
    value(0; None) { }
}

controladdin MyControlAddIn
{
    [|REQUESTEDHEIGHT|] = 320;
    [|VERTICALSTRETCH|] = true;

    event ControlReady(CallbackUrl: [|TEXT|]; Data: [|JSONOBJECT|]);

    procedure ShowReason(Reason: [|ENUM|] [|"MY REASON"|]);

    procedure SetContent(Data: [|JSONOBJECT|]; Html: [|TEXT|]);
}
