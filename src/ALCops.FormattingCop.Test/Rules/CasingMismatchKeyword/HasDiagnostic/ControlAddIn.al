enum 50100 "My Reason"
{
    value(0; None) { }
}

[|CONTROLADDIN|] MyControlAddIn
{
    RequestedHeight = 320;
    VerticalStretch = [|TRUE|];
    HorizontalStretch = [|FALSE|];

    [|EVENT|] ControlReady(CallbackUrl: Text; Data: JsonObject);

    [|PROCEDURE|] ShowReason(Reason: Enum "My Reason");

    [|PROCEDURE|] SetContent(Data: JsonObject; Html: Text);
}
