namespace DotNetMastery.Chapter11.Tests;

public class TraceTests
{
    [Fact]
    public void The_message_span_is_a_child_of_the_server_span()
    {
        IReadOnlyList<SpanLink> links = TraceHop.Hop();
        SpanLink server = links.Single(link => link.Name == "http.server");
        SpanLink client = links.Single(link => link.Name == "http.client");
        SpanLink message = links.Single(link => link.Name == "message.handle");
        SpanLink ingress = links.Single(link => link.Name == "ingress");
        Assert.Equal(client.Id, server.Parent);
        Assert.Equal(ingress.Id, client.Parent);
        Assert.Equal(server.Id, message.Parent);
        Assert.Equal(ingress.Trace, server.Trace);
        Assert.Equal(ingress.Trace, message.Trace);
        Assert.Equal("0000000000000000", ingress.Parent);
    }

    [Fact]
    public void The_add_counter_receives_the_measurement()
    {
        int seen = 0;
        using var listener = new System.Diagnostics.Metrics.MeterListener();
        listener.InstrumentPublished = (instrument, meterListener) =>
        {
            if (instrument.Meter.Name == JournalTelemetry.Name && instrument.Name == "journal.adds")
            {
                meterListener.EnableMeasurementEvents(instrument);
            }
        };
        listener.SetMeasurementEventCallback<int>((_, value, _, _) => seen += value);
        listener.Start();
        JournalTelemetry.Adds.Add(1);
        listener.RecordObservableInstruments();
        Assert.Equal(1, seen);
    }
}
