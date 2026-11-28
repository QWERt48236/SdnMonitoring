namespace NetworkStructure;

public static class StructureBuilder
{
    public static NetworkStructureMessage Build(long cycleId, List<SwitchRecord> switches, List<LinkRecord> links, List<HostRecord> hosts)
    {
        var orderedDpids = switches.Select(s => s.Dpid).Distinct().OrderBy(d => d, StringComparer.Ordinal).ToList();
        var switchIndex = new Dictionary<string, string>();
        var dpidToIndex = new Dictionary<string, int>();
        for (var i = 0; i < orderedDpids.Count; i++)
        {
            var index = i + 1;
            switchIndex[index.ToString()] = orderedDpids[i];
            dpidToIndex[orderedDpids[i]] = index;
        }

        var n = orderedDpids.Count;
        var adjacency = new int[n + 1][];
        for (var i = 1; i <= n; i++)
        {
            adjacency[i] = new int[n + 1];
        }

        var edgePorts = new List<EdgePortRecord>();
        foreach (var link in links)
        {
            if (!dpidToIndex.TryGetValue(link.SrcDpid, out var i) || !dpidToIndex.TryGetValue(link.DstDpid, out var j))
            {
                Console.WriteLine($"[structure] пропуск каналу {link.SrcDpid}->{link.DstDpid}: комутатор невідомий Switch Identifier-у цього циклу");
                continue;
            }

            adjacency[i][j] = 1;
            adjacency[j][i] = 1;

            edgePorts.Add(new EdgePortRecord
            {
                I = i,
                J = j,
                ISwitch = link.SrcDpid,
                IPort = link.SrcPort,
                JSwitch = link.DstDpid,
                JPort = link.DstPort
            });
        }

        var hostAttachments = new List<HostAttachmentRecord>();
        foreach (var host in hosts)
        {
            if (!dpidToIndex.TryGetValue(host.AttachmentSwitch, out var attachmentIndex))
            {
                Console.WriteLine($"[structure] пропуск хоста {string.Join(",", host.Mac)}: комутатор {host.AttachmentSwitch} невідомий цього циклу");
                continue;
            }

            foreach (var mac in host.Mac)
            {
                hostAttachments.Add(new HostAttachmentRecord
                {
                    Mac = mac,
                    Ipv4 = host.Ipv4,
                    AttachmentSwitch = host.AttachmentSwitch,
                    AttachmentPort = host.AttachmentPort,
                    AttachmentIndex = attachmentIndex
                });
            }
        }

        return new NetworkStructureMessage
        {
            CycleId = cycleId,
            ProducedAtUtc = DateTime.UtcNow,
            SwitchIndex = switchIndex,
            N = n,
            Adjacency = adjacency,
            EdgePorts = edgePorts,
            Hosts = hostAttachments
        };
    }
}
