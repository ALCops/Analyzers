enum 50100 "My Reason"
{
    value(0; None) { }
}

controladdin [|MyControlAddIn|]
{
    [|RequestedHeight|] = 320;
    [|VerticalStretch|] = true;

    event [|ControlReady|]([|CallbackUrl|]: [|Text|]; [|Data|]: [|JsonObject|]);

    procedure [|ShowReason|]([|Reason|]: [|Enum|] [|"My Reason"|]);

    procedure [|SetContent|]([|Data|]: [|JsonObject|]; [|Html|]: [|Text|]);
}
